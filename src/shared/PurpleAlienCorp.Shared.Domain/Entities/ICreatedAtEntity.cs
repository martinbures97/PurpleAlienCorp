namespace PurpleAlienCorp.Shared.Domain.Entities;

public interface ICreatedAtEntity : IEntity
{
    DateTimeOffset CreatedAt { get; set; }
}