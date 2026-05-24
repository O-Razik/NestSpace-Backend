using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.Filters;
using UserSpaceService.ABS.IHelpers;
using UserSpaceService.ABS.Models;
using UserSpaceService.ABS.IRepositories;
using UserSpaceService.ABS.IServices;
using NestSpace.Contracts.Enums;
using NestSpace.Contracts.Events.Space;
using NestSpace.Contracts.Messaging;
using UserSpaceService.BLL.Helpers;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Services;

public class SpaceService(
    ISpaceRepository spaceRepository,
    ISpaceRoleRepository spaceRoleRepository,
    ISpaceMemberRepository spaceMemberRepository,
    ISubgroupRepository subgroupRepository,
    IUserRepository userRepository,
    IEventPublisher eventPublisher,
    IDateTimeProvider dateTimeProvider,
    ILanguageContext languageContext)
    : ISpaceService
{
    public async Task<PagedResult<Space>> SearchSpacesAsync(SpaceFilter filter)
    {
        return await spaceRepository.SearchAsync(filter);
    }

    public async Task<IEnumerable<Space>> GetAllSpacesOfUserAsync(Guid userId)
    {
        var user = await userRepository.GetByIdAsync(userId) 
                    ?? throw new KeyNotFoundException($"User with ID {userId} not found.");

        return await spaceRepository.GetAllSpacesOfUserAsync(user.Id);
    }

    public async Task<Space?> GetSpaceByIdAsync(Guid spaceId)
    {
        var space = await spaceRepository.GetByIdAsync(spaceId);
        return space;
    }

    public async Task<Space> CreateSpaceAsync(CreateSpaceDto createSpaceDto)
    {
        if (await spaceRepository.SearchByNameAsync(createSpaceDto.Name) != null)
        {
            throw new InvalidOperationException($"A space with the name '{createSpaceDto.Name}' already exists.");
        }

        var creator = await userRepository.GetByIdAsync(createSpaceDto.CreatorId)
                      ?? throw new InvalidOperationException("Creator user ID is not available.");
        
        foreach (var memberId in createSpaceDto.MemberIds)
        {
            var member = await userRepository.GetByIdAsync(memberId);
            if (member == null)
            {
                throw new KeyNotFoundException($"Member with ID {memberId} not found.");
            }
        }

        var lang = languageContext.Lang;
        var (ownerRoleName, memberRoleName) = lang switch
        {
            "uk" => ("Власник", "Учасник"),
            _    => ("Owner", "Member"),
        };

        var space = await spaceRepository.CreateAsync(
            creator.Id,
            createSpaceDto.Name,
            [..createSpaceDto.MemberIds],
            createSpaceDto.AvatarUrl,
            ownerRoleName,
            memberRoleName);

        var spaceCreateEvent = new SpaceCreateEvent
        {
            SpaceId   = space.Id,
            CreatorId = createSpaceDto.CreatorId,
            MemberIds = [..createSpaceDto.MemberIds],
            CreatedAt = dateTimeProvider.UtcNow,
            Language  = lang,
        };

        await eventPublisher.PublishAsync(
            spaceCreateEvent,
            routingKey: RoutingKeys.SpaceCreate,
            exchangeName: Exchanges.Space
        );
        
        await PublishSpaceActivityLogAsync(
            space.Id, creator.Id,
            ActivityLogType.SpaceCreated,
            new Dictionary<string, string>
            {
                ["spaceName"] = space.Name,
                ["userName"]  = creator.Username
            });

        foreach (var member in space.Members)
        {
            var role = space.Roles.FirstOrDefault(r => r.Id == member.RoleId);
            Guard.AgainstNull(role);
            await PublishMemberAddedAsync(space.Id, member.UserId, member.RoleId);
            await PublishMemberRoleChangedAsync(space.Id, member.UserId, role.RolePermissions, Permission.None);
        }

        return space;
    }

    public async Task<Space?> UpdateSpaceAsync(Guid spaceId, string name, string? avatarUrl, Guid memberId)
    {
        Guard.AgainstNullOrWhiteSpace(name);
        var space = await spaceRepository.GetByIdAsync(spaceId)
            ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");

        if (!space.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        {
            if (await spaceRepository.SearchByNameAsync(name) != null)
                throw new InvalidOperationException($"A space with the name '{name}' already exists.");
        }

        space.Name = name;
        if (avatarUrl != null) space.AvatarUrl = avatarUrl;

        var result = await spaceRepository.UpdateAsync(space);

        if (result != null)
        {
            await PublishSpaceActivityLogAsync(
                space.Id, memberId,
                ActivityLogType.SpaceUpdated,
                new Dictionary<string, string> { ["spaceName"] = name });
        }

        return result;
    }

    public async Task<Space?> UpdateSpaceAvatarAsync(Guid spaceId, string? avatarUrl, Guid memberId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var space = await spaceRepository.GetByIdAsync(spaceId)
            ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");
        space.AvatarUrl = avatarUrl;
        return await spaceRepository.UpdateAsync(space);
    }

    public async Task<bool> DeleteSpaceAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var result = await spaceRepository.DeleteAsync(spaceId);

        if (result)
        {
            var deleteEvent = new SpaceDeletedEvent
            {
                SpaceId = spaceId,
                DeletedAt = dateTimeProvider.UtcNow
            };

            await eventPublisher.PublishAsync(
                deleteEvent,
                routingKey: RoutingKeys.SpaceDeleted,
                exchangeName: Exchanges.Space
            );
        }
        
        return result;
    }

    public async Task<SpaceRole> CreateSpaceRoleAsync(
        Guid spaceId, string roleName,
        Permission permissions, Guid memberId)
    {
        Guard.AgainstNullOrWhiteSpace(roleName);
        var space = await spaceRepository.GetByIdAsync(spaceId)
                    ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");

        if (space.Roles.Any(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"A role with the name '{roleName}' already exists in this space.");
        }
        
        var result = await spaceRoleRepository.CreateAsync(spaceId, roleName, permissions);

        await PublishSpaceActivityLogAsync(
            space.Id, memberId,
            ActivityLogType.SpaceRoleCreated,
            new Dictionary<string, string>
            {
                ["roleName"]  = roleName,
                ["spaceName"] = space.Name
            });

        return result;
    }

    public async Task<SpaceRole?> UpdateSpaceRoleAsync(SpaceRole spaceRole, Guid memberId)
    {
        Guard.AgainstNull(spaceRole);
        Guard.AgainstEmptyGuid(spaceRole.Id);

        var existingRole = await spaceRoleRepository.GetByIdAsync(spaceRole.Id)
                            ?? throw new KeyNotFoundException($"Space role with ID {spaceRole.Id} not found.");

        Guard.AgainstNullOrWhiteSpace(spaceRole.Name);
        var prevPermissions = existingRole.RolePermissions;

        if (existingRole.IsSystem)
        {
            if (spaceRole.RolePermissions != existingRole.RolePermissions)
            {
                throw new InvalidOperationException("Permissions of a system role cannot be changed.");
            }
            existingRole.Name = spaceRole.Name;
        }
        else
        {
            existingRole.Name = spaceRole.Name;
            existingRole.RolePermissions = spaceRole.RolePermissions;
        }

        var result = await spaceRoleRepository.UpdateAsync(existingRole);

        if (result != null)
        {
            await PublishSpaceActivityLogAsync(
                existingRole.SpaceId, memberId,
                ActivityLogType.SpaceRoleUpdated,
                new Dictionary<string, string> { ["roleName"] = spaceRole.Name });

            if (prevPermissions != result.RolePermissions)
            {
                var affected = await spaceMemberRepository.GetByRoleAsync(result.Id);
                foreach (var m in affected)
                {
                    await PublishMemberRoleChangedAsync(
                        result.SpaceId, m.UserId, result.RolePermissions, prevPermissions);
                }
            }
        }

        return result;
    }

    public async Task<bool> DeleteSpaceRoleAsync(Guid spaceId, Guid roleId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(roleId);

        var space = await spaceRepository.GetByIdAsync(spaceId)
                        ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");

        var role = await spaceRoleRepository.GetByIdAsync(roleId);
        if (role == null || role.SpaceId != space.Id)
        {
            throw new KeyNotFoundException($"Role with ID {roleId} not found in space {spaceId}.");
        }

        if (role.IsSystem)
        {
            throw new InvalidOperationException("System roles cannot be deleted.");
        }

        var result = await spaceRoleRepository.DeleteAsync(roleId);
        
        if (result)
        {
            await PublishSpaceActivityLogAsync(
                space.Id, memberId,
                ActivityLogType.SpaceRoleDeleted,
                new Dictionary<string, string>
                {
                    ["roleName"]  = role.Name,
                    ["spaceName"] = space.Name
                });
        }

        return result;
    }

    public async Task<SpaceMember> AddMemberToSpaceAsync(Guid spaceId, Guid userId, Guid roleId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstEmptyGuid(roleId);

        var space = await spaceRepository.GetByIdAsync(spaceId) 
                    ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");
        var user = await userRepository.GetByIdAsync(userId) 
                    ?? throw new KeyNotFoundException($"User with ID {userId} not found.");

        var role = await spaceRoleRepository.GetByIdAsync(roleId);
        if (role == null || role.SpaceId != spaceId)
        {
            throw new KeyNotFoundException($"Role with ID {roleId} not found in space {spaceId}.");
        }

        var existingMember = await spaceMemberRepository.GetByIdAsync(space.Id, user.Id);
        
        if (existingMember != null)
        {
            throw new InvalidOperationException($"User with ID {userId} is already a member of space {spaceId}.");
        }

        var result = await spaceMemberRepository.CreateAsync(spaceId, userId, roleId);

        await PublishSpaceActivityLogAsync(
            space.Id, user.Id,
            ActivityLogType.MemberAdded,
            new Dictionary<string, string>
            {
                ["userName"]  = user.Username,
                ["roleName"]  = role.Name,
                ["spaceName"] = space.Name
            });

        await PublishMemberAddedAsync(space.Id, user.Id, role.Id);
        await PublishMemberRoleChangedAsync(space.Id, user.Id, role.RolePermissions, Permission.None);

        return result;
    }

    public async Task<SpaceMember?> UpdateSpaceMemberAsync(SpaceMember spaceMember)
    {
        Guard.AgainstNull(spaceMember);
        Guard.AgainstEmptyGuid(spaceMember.SpaceId);
        Guard.AgainstEmptyGuid(spaceMember.UserId);

        var existingMember = await spaceMemberRepository.GetByIdAsync(spaceMember.SpaceId, spaceMember.UserId)
                            ?? throw new KeyNotFoundException($"Member with User ID {spaceMember.UserId} not found in space {spaceMember.SpaceId}.");

        var prevRoleId = existingMember.RoleId;
        var prevPermissions = existingMember.Role.RolePermissions;

        if (spaceMember.RoleId != prevRoleId)
        {
            var targetRole = await spaceRoleRepository.GetByIdAsync(spaceMember.RoleId)
                             ?? throw new KeyNotFoundException($"Role {spaceMember.RoleId} not found.");
            if (targetRole.IsSystem)
            {
                throw new InvalidOperationException("Use the transfer-ownership endpoint to grant the Owner role.");
            }
            if (existingMember.Role.IsSystem)
            {
                throw new InvalidOperationException("Use the transfer-ownership endpoint to revoke the Owner role.");
            }
        }

        existingMember.RoleId = spaceMember.RoleId;
        existingMember.SpaceUsername = spaceMember.SpaceUsername;
        existingMember.SubgroupId = spaceMember.SubgroupId;

        var result = await spaceMemberRepository.UpdateAsync(existingMember);

        if (result != null)
        {
            await PublishSpaceActivityLogAsync(
                existingMember.SpaceId,
                existingMember.UserId,
                ActivityLogType.MemberUpdated,
                new Dictionary<string, string>
                {
                    ["userName"] = existingMember.User?.Username ?? existingMember.UserId.ToString()
                });

            if (prevRoleId != result.RoleId)
            {
                await PublishMemberRoleChangedAsync(
                    result.SpaceId, result.UserId, result.Role.RolePermissions, prevPermissions);
            }
        }
        return result;
    }

    public async Task<bool> RemoveMemberFromSpaceAsync(Guid spaceId, Guid userId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(userId);

        var space = await spaceRepository.GetByIdAsync(spaceId)
                        ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");

        var member = await spaceMemberRepository.GetByIdAsync(space.Id, userId)
                        ?? throw new KeyNotFoundException($"Member with User ID {userId} not found in space {spaceId}.");

        var ownerRole = space.Roles.FirstOrDefault(r => r.IsSystem);
        if (ownerRole is not null && member.RoleId == ownerRole.Id)
        {
            await AutoTransferOwnerOnLeaveAsync(space, userId, ownerRole);
        }

        var result = await spaceMemberRepository.DeleteAsync(spaceId, userId);

        if (result)
        {
            await PublishSpaceActivityLogAsync(
                space.Id, member.UserId,
                ActivityLogType.MemberRemoved,
                new Dictionary<string, string>
                {
                    ["userName"]  = member.User?.Username ?? member.UserId.ToString(),
                    ["spaceName"] = space.Name
                });

            await eventPublisher.PublishAsync(
                new SpaceMemberRemovedEvent
                {
                    SpaceId = space.Id,
                    UserId = member.UserId,
                    RemovedAt = dateTimeProvider.UtcNow
                },
                routingKey: RoutingKeys.SpaceMemberRemoved,
                exchangeName: Exchanges.Space
            );
        }

        return result;
    }

    public async Task<IReadOnlyList<SpaceMember>> GetSpaceMembersAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        return await spaceMemberRepository.GetBySpaceAsync(spaceId);
    }

    public async Task<IEnumerable<Subgroup>> GetSubgroupsBySpaceAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        return await subgroupRepository.GetBySpaceAsync(spaceId);
    }

    public async Task<Subgroup> CreateSubgroupAsync(Guid spaceId, string name, Guid memberId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNullOrWhiteSpace(name);

        var space = await spaceRepository.GetByIdAsync(spaceId)
            ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");

        var created = await subgroupRepository.CreateAsync(spaceId, name);

        await PublishSpaceActivityLogAsync(
            space.Id, memberId,
            ActivityLogType.SubgroupCreated,
            new Dictionary<string, string>
            {
                ["subgroupId"]   = created.Id.ToString(),
                ["subgroupName"] = created.Name,
                ["spaceName"]    = space.Name
            });

        return created;
    }

    public async Task<bool> DeleteSubgroupAsync(Guid spaceId, Guid subgroupId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(subgroupId);

        var subgroup = await subgroupRepository.GetByIdAsync(subgroupId);
        if (subgroup == null || subgroup.SpaceId != spaceId)
            throw new KeyNotFoundException($"Subgroup with ID {subgroupId} not found in space {spaceId}.");

        var space = await spaceRepository.GetByIdAsync(spaceId);
        var deleted = await subgroupRepository.DeleteAsync(subgroupId);

        if (deleted)
        {
            await PublishSpaceActivityLogAsync(
                spaceId, memberId,
                ActivityLogType.SubgroupDeleted,
                new Dictionary<string, string>
                {
                    ["subgroupId"]   = subgroup.Id.ToString(),
                    ["subgroupName"] = subgroup.Name,
                    ["spaceName"]    = space?.Name ?? spaceId.ToString()
                });
        }

        return deleted;
    }

    private Task PublishSpaceActivityLogAsync(
        Guid spaceId, Guid memberId, string type, IDictionary<string, string> @params)
    {
        var logEvent = new SpaceActivityLogEvent
        {
            SpaceId = spaceId,
            MemberId = memberId,
            Type = type,
            Params = new Dictionary<string, string>(@params),
            ActivityAt = dateTimeProvider.UtcNow
        };

        return eventPublisher.PublishAsync(
            logEvent,
            routingKey: RoutingKeys.SpaceActivityLog,
            exchangeName: Exchanges.Log
        );
    }

    private Task PublishMemberAddedAsync(Guid spaceId, Guid userId, Guid roleId) =>
        eventPublisher.PublishAsync(
            new SpaceMemberAddedEvent
            {
                SpaceId = spaceId,
                UserId = userId,
                RoleId = roleId,
                AddedAt = dateTimeProvider.UtcNow
            },
            routingKey: RoutingKeys.SpaceMemberAdded,
            exchangeName: Exchanges.Space
        );

    private Task PublishMemberRoleChangedAsync(
        Guid spaceId, Guid userId,
        Permission newPermissions, Permission previousPermissions) =>
        eventPublisher.PublishAsync(
            new SpaceMemberRoleChangedEvent
            {
                SpaceId = spaceId,
                UserId = userId,
                NewPermissions = (long)newPermissions,
                PreviousPermissions = (long)previousPermissions,
                ChangedAt = dateTimeProvider.UtcNow
            },
            routingKey: RoutingKeys.SpaceMemberRoleChanged,
            exchangeName: Exchanges.Space
        );


    public async Task TransferOwnershipAsync(Guid spaceId, Guid currentOwnerId, Guid newOwnerId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(currentOwnerId);
        Guard.AgainstEmptyGuid(newOwnerId);

        if (currentOwnerId == newOwnerId)
        {
            throw new InvalidOperationException("New owner must be different from the current owner.");
        }

        var space = await spaceRepository.GetByIdAsync(spaceId)
                        ?? throw new KeyNotFoundException($"Space with ID {spaceId} not found.");

        var ownerRole = space.Roles.FirstOrDefault(r => r.IsSystem)
                        ?? throw new InvalidOperationException("Space has no owner role.");

        var current = await spaceMemberRepository.GetByIdAsync(spaceId, currentOwnerId)
                        ?? throw new KeyNotFoundException($"Current owner {currentOwnerId} is not a member of this space.");
        if (current.RoleId != ownerRole.Id)
        {
            throw new InvalidOperationException("Caller is not the current owner of this space.");
        }

        var next = await spaceMemberRepository.GetByIdAsync(spaceId, newOwnerId)
                        ?? throw new KeyNotFoundException($"New owner {newOwnerId} is not a member of this space.");

        var defaultMemberRole = ResolveDefaultMemberRole(space, ownerRole);
        current.RoleId = defaultMemberRole.Id;
        next.RoleId    = ownerRole.Id;

        await spaceMemberRepository.UpdateAsync(current);
        await spaceMemberRepository.UpdateAsync(next);

        await PublishMemberRoleChangedAsync(spaceId, currentOwnerId,
            defaultMemberRole.RolePermissions, ownerRole.RolePermissions);
        await PublishMemberRoleChangedAsync(spaceId, newOwnerId,
            ownerRole.RolePermissions, defaultMemberRole.RolePermissions);

        await PublishSpaceActivityLogAsync(
            spaceId, currentOwnerId,
            ActivityLogType.MemberUpdated,
            new Dictionary<string, string>
            {
                ["fromUserId"] = currentOwnerId.ToString(),
                ["toUserId"]   = newOwnerId.ToString(),
                ["roleName"]   = ownerRole.Name,
            });
    }

    private async Task AutoTransferOwnerOnLeaveAsync(Space space, Guid leavingOwnerId, SpaceRole ownerRole)
    {
        var others = space.Members.Where(m => m.UserId != leavingOwnerId).ToList();
        if (others.Count == 0) return; // last member leaving — space will be empty, nothing to transfer.

        var heir = others
            .Select(m => new
            {
                Member = m,
                Role   = space.Roles.FirstOrDefault(r => r.Id == m.RoleId),
            })
            .OrderByDescending(x => x.Role is not null ? PopCount((long)x.Role.RolePermissions) : 0)
            .ThenBy(x => x.Member.JoinedAt)
            .First()
            .Member;

        var defaultMemberRole = ResolveDefaultMemberRole(space, ownerRole);
        var previousHeirRole  = space.Roles.FirstOrDefault(r => r.Id == heir.RoleId) ?? defaultMemberRole;

        heir.RoleId = ownerRole.Id;
        await spaceMemberRepository.UpdateAsync(heir);

        await PublishMemberRoleChangedAsync(space.Id, heir.UserId,
            ownerRole.RolePermissions, previousHeirRole.RolePermissions);

        await PublishSpaceActivityLogAsync(
            space.Id, leavingOwnerId,
            ActivityLogType.MemberUpdated,
            new Dictionary<string, string>
            {
                ["fromUserId"] = leavingOwnerId.ToString(),
                ["toUserId"]   = heir.UserId.ToString(),
                ["roleName"]   = ownerRole.Name,
                ["reason"]     = "auto-transfer-on-owner-leave",
            });
    }

    private static SpaceRole ResolveDefaultMemberRole(Space space, SpaceRole ownerRole)
    {
        return space.Roles.FirstOrDefault(r => !r.IsSystem && r.Id != ownerRole.Id)
               ?? throw new InvalidOperationException("Space has no non-system role to fall back to.");
    }

    private static int PopCount(long value) => System.Numerics.BitOperations.PopCount((ulong)value);
}

