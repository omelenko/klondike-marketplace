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
        CreateMap<StoreWishlistItemCommand, WishlistItem>()
            .ForMember(dest => dest.WishlistId, opt => opt.MapFrom(src => src.WishlistId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));

        CreateMap<WishlistItem, WishlistItemResponse>()
            .ForMember(dest => dest.WishlistId, opt => opt.MapFrom(src => src.WishlistId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId));

        // Mapping for updating a WishlistItem (UpdateWishlistItemCommand -> WishlistItem)
        // If you wish to update any fields like WishlistId or ProductId, uncomment the update functionality.
        // CreateMap<UpdateWishlistItemCommand, WishlistItem>()
        //    .ForMember(dest => dest.WishlistId, opt => opt.MapFrom(src => src.WishlistId))
        //    .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId));
    }
}
