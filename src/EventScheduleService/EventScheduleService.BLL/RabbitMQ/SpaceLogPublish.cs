using EventScheduleService.ABS.IHelpers;
using NestSpace.Contracts.Events.Space;
using NestSpace.Contracts.Messaging;

namespace EventScheduleService.BLL.RabbitMQ;

public class SpaceLogPublish(
    IEventPublisher eventPublisher,
    IDateTimeProvider dateTimeProvider)
{
    public Task PublishSpaceActivityLogAsync(
        Guid spaceId, Guid memberId,
        string type, IDictionary<string, string> @params)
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
}
