namespace PurpleAlienCorp.Shared.Application.Pagination;

public record CollectionResult<T>(IReadOnlyList<T> Items);