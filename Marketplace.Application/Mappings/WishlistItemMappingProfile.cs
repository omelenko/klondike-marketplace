using AutoMapper;
using Marketplace.Application.Commands.WishlistItem;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class WishlistItemMappingProfile : Profile
{
    public WishlistItemMappingProfile()
    {
        // Mapping for creating a WishlistItem (StoreWishlistItemCommand -> WishlistItem)
        CreateMap<WishlistItem, WishlistItemResponse>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductSlug, opt => opt.MapFrom(src => src.Product.Slug.Value))
            .ForMember(dest => dest.ProductImage, opt => opt.Ignore())
            .ForMember(dest => dest.ProductStock, opt => opt.MapFrom(src => src.Product.Stock))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Product.Price.Currency.ToString()));

        CreateMap<StoreWishlistItemCommand, WishlistItem>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.WishlistId, opt => opt.MapFrom(src => src.WishlistId));
        // Mapping for updating a WishlistItem (UpdateWishlistItemCommand -> WishlistItem)
        // If you wish to update any fields like WishlistId or ProductId, uncomment the update functionality.
        // CreateMap<UpdateWishlistItemCommand, WishlistItem>()
        //    .ForMember(dest => dest.WishlistId, opt => opt.MapFrom(src => src.WishlistId))
        //    .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId));
    }
}
