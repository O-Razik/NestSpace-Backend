namespace NestSpace.Contracts.Messaging;

public static class Exchanges
{
    public static readonly string Chat     = "chat.exchange";
    public static readonly string Space    = "space.exchange";
    public static readonly string Log      = "log.exchange";
    public static readonly string Schedule = "schedule.exchange";

    public static readonly IReadOnlyList<string> All = [Chat, Space, Log, Schedule];
}
