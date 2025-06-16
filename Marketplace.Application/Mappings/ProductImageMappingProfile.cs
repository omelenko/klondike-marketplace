using AutoMapper;
using Marketplace.Application.Commands.ProductImage;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class ProductImageMappingProfile : Profile
{
    public ProductImageMappingProfile()
    {
        // Мапінг для створення зображення продукту (StoreProductImageCommand -> ProductImage)
        CreateMap<StoreProductImageCommand, ProductImage>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => new Url(src.Image)))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid())); // генеруємо новий Id

        CreateMap<ProductImage, ProductImageResponse>()
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image.Value))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order))
            .ForMember(dest => dest.IsMain, opt => opt.MapFrom(src => src.IsMain))
            .ForMember(dest => dest.AltText, opt => opt.MapFrom(src => src.AltText))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

        // Мапінг для оновлення зображення продукту (UpdateProductImageCommand -> ProductImage)
        //CreateMap<UpdateProductImageCommand, ProductImage>()
        //    .ForMember(dest => dest.Image, opt => opt.MapFrom(src => new Url(src.ImageUrl)));
    }
}
