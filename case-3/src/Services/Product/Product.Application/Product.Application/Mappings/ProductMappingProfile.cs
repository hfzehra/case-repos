using AutoMapper;
using Product.Application.DTOs;
using Product.Domain.Entities;

namespace Product.Application.Mappings;

/// <summary>
/// AutoMapper profile for Product mappings.
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<ProductEntity, ProductDto>();
        CreateMap<CreateProductDto, ProductEntity>();
        CreateMap<UpdateProductDto, ProductEntity>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
