namespace PurpleAlienCorp.Shared.Application.Pagination;

public record Page<T>(IReadOnlyList<T> Items, PageMetadata Metadata) : CollectionResult<T>(Items);