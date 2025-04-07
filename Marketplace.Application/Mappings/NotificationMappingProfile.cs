using AutoMapper;
using Marketplace.Application.Commands.Notification;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

public class NotificationMappingProfile : Profile
{
    public NotificationMappingProfile()
    {
        CreateMap<StoreNotificationCommand, Notification>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Text))
            .ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

        CreateMap<Notification, NotificationResponse>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Text))
            .ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => false));

        // Мапінг для оновлення сповіщення (UpdateNotificationCommand -> Notification)
        //CreateMap<UpdateNotificationCommand, Notification>()
        //    .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
        //    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()); // Час створення не змінюється
    }
}
