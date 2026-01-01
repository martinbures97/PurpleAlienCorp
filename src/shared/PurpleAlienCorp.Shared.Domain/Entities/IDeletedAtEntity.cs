namespace PurpleAlienCorp.Shared.Domain.Entities;

public interface IDeletedAtEntity : IEntity
{
    DateTimeOffset? DeletedAt { get; set; }
}