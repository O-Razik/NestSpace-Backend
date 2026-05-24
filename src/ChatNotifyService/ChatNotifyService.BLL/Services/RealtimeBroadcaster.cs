using System.Net.Http.Json;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NestSpace.Contracts.Events.Space;

namespace ChatNotifyService.BLL.Services;

public class RealtimeBroadcaster(
    IHubContext<NotificationHub> hubContext,
    ISpaceMembershipRepository membershipRepository,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<RealtimeBroadcaster> logger) : IRealtimeBroadcaster
{
    private const string SpaceActivityMethod = "SpaceActivity";
    private const string ChatMessageMethod   = "ChatMessage";
    private const int ContentPreviewLength   = 200;

    public async Task BroadcastSpaceActivityAsync(SpaceActivityLogEvent evt)
    {
        var members = await GetOrFetchMembersAsync(evt.SpaceId);
        if (members.Count == 0) return;

        var groups = members.Select(uid => $"user:{uid}").ToArray();
        await hubContext.Clients.Groups(groups).SendAsync(SpaceActivityMethod, evt);
    }

    public async Task BroadcastChatMessageAsync(Chat chat, Message message)
    {
        if (chat.Members.Count == 0)
        {
            logger.LogWarning("Chat {ChatId} has no members — message broadcast skipped", chat.Id);
            return;
        }

        var preview = message.Content.Length > ContentPreviewLength
            ? message.Content[..ContentPreviewLength] + "…"
            : message.Content;

        var payload = new
        {
            ChatId   = chat.Id,
            ChatName = chat.Name,
            SpaceId  = chat.SpaceId,
            Message = new
            {
                Id        = message.Id,
                SenderId  = message.SenderId,
                Content   = preview,
                CreatedAt = message.CreatedAt,
                IsEdited  = message.IsEdited,
                IsDeleted = message.IsDeleted
            }
        };

        var groups = chat.Members.Select(m => $"user:{m.MemberId}").ToArray();
        await hubContext.Clients.Groups(groups).SendAsync(ChatMessageMethod, payload);
    }

    private async Task<IReadOnlyList<Guid>> GetOrFetchMembersAsync(Guid spaceId)
    {
        var cached = await membershipRepository.GetUserIdsBySpaceAsync(spaceId);
        if (cached.Count > 0) return cached;

        var baseUrl = configuration["UserSpaceService:BaseUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            logger.LogWarning("UserSpaceService:BaseUrl not configured — broadcast skipped for SpaceId={SpaceId}", spaceId);
            return [];
        }

        try
        {
            var client = httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(5);

            var userIds = await client.GetFromJsonAsync<List<Guid>>(
                $"api/internal/spaces/{spaceId}/members");

            if (userIds is null || userIds.Count == 0) return [];

            foreach (var uid in userIds)
                await membershipRepository.UpsertAsync(spaceId, uid, DateTime.UtcNow);

            logger.LogInformation("Lazy-loaded {Count} members for SpaceId={SpaceId}", userIds.Count, spaceId);
            return userIds;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to fetch members for SpaceId={SpaceId} — broadcast skipped", spaceId);
            return [];
        }
    }
}
