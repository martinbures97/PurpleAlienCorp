using System.ComponentModel;

namespace PurpleAlienCorp.Api.Requests;

public sealed class PaginationRequest
{
    private const int DefaultPage = 1;
    private const int DefaultPageSize = 10;
    
    [DefaultValue(DefaultPage)]
    public int Page { get; init; } = DefaultPage;
    
    [DefaultValue(DefaultPageSize)]
    public int PageSize { get; init; } = DefaultPageSize;
}