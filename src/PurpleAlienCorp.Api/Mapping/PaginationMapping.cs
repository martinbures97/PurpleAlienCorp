using AutoMapper;
using PurpleAlienCorp.Api.Requests;
using PurpleAlienCorp.Api.Responses.Pagination;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Api.Mapping;

public class PaginationMapping : Profile
{
    public PaginationMapping()
    {
        CreateMap<PaginationRequest, PaginationQuery>();
        CreateMap(typeof(Page<>), typeof(PageResponse<>));
        CreateMap<PageMetadata, PageMetadataResponse>()
            .ForMember(d => d.Pagination, opt => opt.MapFrom(s => s));
        CreateMap<PageMetadata, PaginationMetadataResponse>();

        CreateMap(typeof(CollectionResult<>), typeof(CollectionResponse<>));
    }
}