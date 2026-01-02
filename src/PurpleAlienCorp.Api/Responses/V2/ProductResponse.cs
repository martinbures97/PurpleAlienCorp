using System.ComponentModel.DataAnnotations;

namespace PurpleAlienCorp.Api.Responses.V2;

public sealed class ProductResponse
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;
    
    public string? Description { get; set; }
    
    [Required]
    public string ImageUri { get; set; } = null!;
    
    [Required]
    public decimal Price { get; set; }
}