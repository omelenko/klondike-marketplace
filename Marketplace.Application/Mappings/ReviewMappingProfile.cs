using AutoMapper;
using Marketplace.Application.Commands.Review;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class ReviewMappingProfile : Profile
{
    public ReviewMappingProfile()
    {
        // Мапінг для створення відгуку (StoreReviewCommand -> Review)
        CreateMap<StoreReviewCommand, Review>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.RatingId, opt => opt.MapFrom(src => src.RatingId))
            .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
            .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid())) // генеруємо новий Id
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow)) // генеруємо час створення
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => (DateTime?)null));

        CreateMap<Review, ReviewResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Username : "Unknown"))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email.Value : "Unknown"))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : "Unknown"))
            .ForMember(dest => dest.ProductSlug, opt => opt.MapFrom(src => src.Product != null ? src.Product.Slug.Value : "unknown"))
            .ForMember(dest => dest.RatingId, opt => opt.MapFrom(src => src.RatingId))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Rating != null ? (src.Rating.Service + src.Rating.DeliveryTime + src.Rating.Accuracy) / 3.0 : 0.0))
            .ForMember(dest => dest.ServiceRating, opt => opt.MapFrom(src => src.Rating != null ? src.Rating.Service : 0))
            .ForMember(dest => dest.DeliveryTimeRating, opt => opt.MapFrom(src => src.Rating != null ? src.Rating.DeliveryTime : 0))
            .ForMember(dest => dest.AccuracyRating, opt => opt.MapFrom(src => src.Rating != null ? src.Rating.Accuracy : 0))
            .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
            .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

        // Мапінг для оновлення відгуку (UpdateReviewCommand -> Review)
        //CreateMap<UpdateReviewCommand, Review>()
        //    .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
        //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now)); // оновлюємо час останнього оновлення
    }
}
