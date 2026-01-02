using AutoMapper;
using PurpleAlienCorp.Api.Responses.V1;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Api.Mapping.V1;

public sealed class ProductMapping : Profile
{
    public ProductMapping()
    {
        CreateMap<ProductDto, ProductResponse>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name))
            .ForMember(d => d.Price, opt => opt.MapFrom(s => s.Price))
            .ForMember(d => d.Description, opt => opt.MapFrom(s => s.Description))
            .ForMember(d => d.ImageUri, opt => opt.MapFrom(s => s.ImgUri));

        CreateMap<ProductDto, GetProductResponse>()
            .ForMember(d => d.Product, d => d.MapFrom(s => s));
        
        CreateMap<CollectionResult<ProductDto>, GetProductsResponse>()
            .ForMember(d => d.Items, d => d.MapFrom(s => s.Items));
    }
}