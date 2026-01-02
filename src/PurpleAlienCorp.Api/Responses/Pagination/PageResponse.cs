using System.ComponentModel.DataAnnotations;

namespace PurpleAlienCorp.Api.Responses.Pagination;

public class PageResponse<T> : CollectionResponse<T>
{
    [Required]
    public PageMetadataResponse Metadata { get; init; } = null!;
}
