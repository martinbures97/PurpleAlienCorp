namespace PurpleAlienCorp.Shared.Domain.Entities;

public interface IAuditableEntity : ICreatedAtEntity, IUpdatedAtEntity, IDeletedAtEntity;