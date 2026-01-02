using System.ComponentModel.DataAnnotations;

namespace PurpleAlienCorp.Api.Responses.Pagination;

public sealed class PaginationMetadataResponse
{
    [Required]
    public int Page { get; set; }
    
    [Required]
    public int PageSize { get; set; }
    
    [Required]
    public int Total { get; set; }
}