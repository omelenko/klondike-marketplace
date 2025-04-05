using AutoMapper;
using Marketplace.Application.Commands.Message;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

public class MessageMappingProfile : Profile
{
    public MessageMappingProfile()
    {
        CreateMap<StoreMessageCommand, Message>()
            .ForMember(dest => dest.ChatId, opt => opt.MapFrom(src => src.ChatId))
            .ForMember(dest => dest.SenderId, opt => opt.MapFrom(src => src.SenderId))
            .ForMember(dest => dest.MessageText, opt => opt.MapFrom(src => src.MessageText))
            .ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));


        CreateMap<Message, MessageResponse>()
            .ForMember(dest => dest.ChatId, opt => opt.MapFrom(src => src.ChatId))
            .ForMember(dest => dest.SenderId, opt => opt.MapFrom(src => src.SenderId))
            .ForMember(dest => dest.MessageText, opt => opt.MapFrom(src => src.MessageText))
            .ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => false));

        // Мапінг для оновлення повідомлення (UpdateMessageCommand -> Message)
        //CreateMap<UpdateMessageCommand, Message>()
        //    .ForMember(dest => dest.MessageText, opt => opt.MapFrom(src => src.MessageText))
        //    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()); // Не змінюється час створення
    }
}
