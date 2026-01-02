using System.ComponentModel.DataAnnotations;

namespace PurpleAlienCorp.Api.Responses.Pagination;

public sealed class PageMetadataResponse
{
    [Required]
    public PaginationMetadataResponse Pagination { get; init; } = null!;
}