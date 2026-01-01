using PurpleAlienCorp.Shared.Application;

namespace PurpleAlienCorp.Shared.Infrastructure;

public sealed class UtcClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}