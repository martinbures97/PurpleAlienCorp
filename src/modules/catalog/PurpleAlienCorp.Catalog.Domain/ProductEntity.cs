using PurpleAlienCorp.Shared.Domain.Entities;

namespace PurpleAlienCorp.Catalog.Domain;

public sealed class ProductEntity : AuditableEntity
{
    public string Name { get; private set; } = null!;
    public string ImgUri { get; private set; } = null!;
    public decimal Price { get; private set; }
    public string? Description { get; private set; }

    public void SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ProductDescriptionCannotBeEmptyException();
        }
        
        Description = description;
    }
}