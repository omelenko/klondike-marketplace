using AutoMapper;
using Marketplace.Application.Commands.Favorite;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

public class FavoriteMappingProfile : Profile
{
    public FavoriteMappingProfile()
    {
        CreateMap<StoreFavoriteCommand, Favorite>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new AddressVO(src.Region, src.City, src.Street, src.PostalCode)))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        //// Мапінг для оновлення Favorite (UpdateFavoriteCommand -> Favorite)
        //CreateMap<UpdateFavoriteCommand, Favorite>()
        //    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new AddressVO(
        //        src.Region ?? dest.Address.Region,
        //        src.City ?? dest.Address.City,
        //        src.Street ?? dest.Address.Street,
        //        src.PostalCode ?? dest.Address.PostalCode)))
        //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
    }
}
