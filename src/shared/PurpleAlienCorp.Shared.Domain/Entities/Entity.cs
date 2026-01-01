namespace PurpleAlienCorp.Shared.Domain.Entities;

public abstract class Entity : IEntity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
}