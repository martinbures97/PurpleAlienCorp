using System.ComponentModel.DataAnnotations;

namespace PurpleAlienCorp.Api.Responses.Pagination;

public class CollectionResponse<T>
{
    [Required]
    public IReadOnlyList<T> Items { get; init; } = null!;
}
