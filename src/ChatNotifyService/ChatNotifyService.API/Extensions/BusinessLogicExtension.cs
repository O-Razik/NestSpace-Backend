using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Jobs;
using ChatNotifyService.BLL.Localization;
using ChatNotifyService.BLL.Services;

namespace ChatNotifyService.API.Extensions;

public static class BusinessLogicExtension
{
    public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<GetUserHelper>();
        builder.Services.AddScoped<ILanguageContext, LanguageContext>();
        builder.Services.AddScoped<ITranslator, Translator>();

        builder.Services.AddScoped<IChatService, ChatService>();
        builder.Services.AddScoped<IMessageService, MessageService>();
        builder.Services.AddScoped<IChatNotificationService, ChatNotificationService>();
        builder.Services.AddScoped<ISpaceActivityLogService, SpaceActivityLogService>();
        builder.Services.AddScoped<SpaceActivityLogHelper>();

        builder.Services.AddScoped<ITaskService, TaskService>();
        builder.Services.AddScoped<INoteService, NoteService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<INotificationHubService, NotificationHubService>();
        builder.Services.AddScoped<IRealtimeBroadcaster, RealtimeBroadcaster>();
        builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();
        builder.Services.AddSingleton<IPresenceTracker, PresenceTracker>();
        builder.Services.AddHostedService<TaskDeadlineNotificationJob>();
        builder.Services.AddHttpClient();

        return builder;
    }
}
