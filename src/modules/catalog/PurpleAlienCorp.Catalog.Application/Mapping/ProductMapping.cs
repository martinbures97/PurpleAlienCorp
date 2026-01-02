using AutoMapper;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Application.Mapping;

public class ProductMapping : Profile
{
    public ProductMapping()
    {
        CreateMap<ProductEntity, ProductDto>()
            .ForMember(s => s.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(s => s.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(s => s.Price, opt => opt.MapFrom(src => src.Price))
            .ForMember(s => s.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(s => s.ImgUri, opt => opt.MapFrom(src => src.ImgUri));
    }
}