namespace PurpleAlienCorp.Catalog.Contracts;

public class ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string ImgUri { get; init; } = null!;
    public decimal Price { get; init; }
    public string? Description { get; init; }
}