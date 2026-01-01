namespace PurpleAlienCorp.Shared.Domain;

public sealed class EntityNotFoundException : KeyNotFoundException
{
    public EntityNotFoundException(string entityName, Guid id) : base($"Entity '{entityName}' with ID: '{id}' not found.")
    {
    }
}