namespace PurpleAlienCorp.Shared.Domain.Entities;

public interface IUpdatedAtEntity : IEntity
{
    DateTimeOffset? UpdatedAt { get; set; }
}