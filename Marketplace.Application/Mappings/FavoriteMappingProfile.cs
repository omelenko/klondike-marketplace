using AutoMapper;
using Marketplace.Application.Commands.Favorite;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class FavoriteMappingProfile : Profile
{
    public FavoriteMappingProfile()
    {
        CreateMap<StoreFavoriteCommand, Favorite>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<Favorite, FavoriteResponse>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductSlug, opt => opt.MapFrom(src => src.Product.Slug.Value))
            .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.Product.Meta.Image != null ? src.Product.Meta.Image.Value : null))
            .ForMember(dest => dest.ProductPrice, opt => opt.MapFrom(src => $"{src.Product.Price.Amount} {src.Product.Price.Currency}"))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

        // Мапінг для оновлення Favorite (UpdateFavoriteCommand -> Favorite)
        CreateMap<UpdateFavoriteCommand, Favorite>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
    }
}
