using System.Text.Json;
using System.Text.Json.Serialization;

namespace EventScheduleService.API.Helpers;

public sealed class TimeSpanJsonConverter : JsonConverter<TimeSpan>
{
    public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
        {
            return TimeSpan.Zero;
        }

        if (TimeSpan.TryParseExact(value, @"hh\:mm\:ss", null, out var result) ||
            TimeSpan.TryParse(value, out result))
        {
            return result;
        }

        throw new JsonException($"Cannot parse '{value}' as TimeSpan. Expected format: HH:mm:ss");
    }

    public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(@"hh\:mm\:ss"));
    }
}
