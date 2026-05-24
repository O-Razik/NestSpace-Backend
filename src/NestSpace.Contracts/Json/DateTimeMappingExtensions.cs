namespace NestSpace.Contracts.Json;

public static class DateTimeMappingExtensions
{
    public static DateTimeOffset ToUtcOffset(this DateTime dt) =>
        new(DateTime.SpecifyKind(dt, DateTimeKind.Utc));

    public static DateTimeOffset? ToUtcOffset(this DateTime? dt) =>
        dt.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(dt.Value, DateTimeKind.Utc)) : null;

    public static DateTime ToUtcDateTime(this DateTimeOffset dto) => dto.UtcDateTime;

    public static DateTime? ToUtcDateTime(this DateTimeOffset? dto) => dto?.UtcDateTime;
}
