namespace PurpleAlienCorp.Shared.Application;

public interface IClock
{
    DateTimeOffset Now { get; }
}