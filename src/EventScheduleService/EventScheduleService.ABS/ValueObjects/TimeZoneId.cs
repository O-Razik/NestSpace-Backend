using TimeZoneConverter;

namespace EventScheduleService.ABS.ValueObjects;

public sealed class TimeZoneId
{
    public string Value { get; }

    private TimeZoneId(string value)
    {
        Value = value;
    }

    public static TimeZoneId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Timezone is required");
        }

        if (!TZConvert.TryGetTimeZoneInfo(value, out _))
        {
            throw new ArgumentException("Invalid timezone");
        }

        return new TimeZoneId(value);
    }

    public override string ToString() => Value;
}
