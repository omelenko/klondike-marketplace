using AutoMapper;
using Marketplace.Application.Commands.Rating;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class RatingMappingProfile : Profile
{
    public RatingMappingProfile()
    {
        // Мапінг для створення рейтингу (StoreRatingCommand -> Rating)
        CreateMap<StoreRatingCommand, Rating>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Service, opt => opt.MapFrom(src => src.Service))
            .ForMember(dest => dest.DeliveryTime, opt => opt.MapFrom(src => src.DeliveryTime))
            .ForMember(dest => dest.Accuracy, opt => opt.MapFrom(src => src.Accuracy))
            .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid())) // генеруємо новий Id
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow)); // генеруємо час створення

        CreateMap<Rating, RatingResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Username : "Unknown"))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email.Value : "Unknown"))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : "Unknown"))
            .ForMember(dest => dest.ProductSlug, opt => opt.MapFrom(src => src.Product != null ? src.Product.Slug.Value : "unknown"))
            .ForMember(dest => dest.Service, opt => opt.MapFrom(src => src.Service))
            .ForMember(dest => dest.DeliveryTime, opt => opt.MapFrom(src => src.DeliveryTime))
            .ForMember(dest => dest.Accuracy, opt => opt.MapFrom(src => src.Accuracy))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => (src.Service + src.DeliveryTime + src.Accuracy) / 3.0))
            .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

        // Мапінг для оновлення рейтингу (UpdateRatingCommand -> Rating)
        //CreateMap<UpdateRatingCommand, Rating>()
        //    .ForMember(dest => dest.Service, opt => opt.MapFrom(src => src.Service))
        //    .ForMember(dest => dest.DeliveryTime, opt => opt.MapFrom(src => src.DeliveryTime))
        //    .ForMember(dest => dest.Accuracy, opt => opt.MapFrom(src => src.Accuracy))
        //    .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment));
    }
}
