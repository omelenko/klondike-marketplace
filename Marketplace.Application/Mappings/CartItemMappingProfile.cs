using AutoMapper;
using Marketplace.Application.Commands.CartItem;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class CartItemMappingProfile : Profile
{
    public CartItemMappingProfile()
    {
        CreateMap<CartItem, CartItemResponse>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductSlug, opt => opt.MapFrom(src => src.Product.Slug.Value))
            .ForMember(dest => dest.ProductImage, opt => opt.Ignore())
            .ForMember(dest => dest.ProductStock, opt => opt.MapFrom(src => src.Product.Stock))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Product.Price.Currency.ToString()))
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.Product.Price.Amount * src.Quantity))
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.Attributes));

        CreateMap<StoreCartItemCommand, CartItem>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CartId, opt => opt.MapFrom(src => src.CartId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.Attributes))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.Cart, opt => opt.Ignore())
            .ForMember(dest => dest.Product, opt => opt.Ignore());
    }
}
