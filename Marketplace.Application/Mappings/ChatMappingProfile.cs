using AutoMapper;
using Marketplace.Application.Commands.Chat;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

public class ChatMappingProfile : Profile
{
    public ChatMappingProfile()
    {
        CreateMap<StoreChatCommand, Chat>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.SellerId, opt => opt.MapFrom(src => src.SellerId))
            .ForMember(dest => dest.BuyerId, opt => opt.MapFrom(src => src.BuyerId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.Messages, opt => opt.MapFrom(src => new List<Message>()));

        CreateMap<Chat, ChatResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.SellerId, opt => opt.MapFrom(src => src.SellerId))
            .ForMember(dest => dest.BuyerId, opt => opt.MapFrom(src => src.BuyerId));

        //CreateMap<UpdateChatCommand, Chat>()
        //    .ForMember(dest => dest.SellerId, opt => opt.MapFrom(src => src.SellerId ?? dest.SellerId))
        //    .ForMember(dest => dest.BuyerId, opt => opt.MapFrom(src => src.BuyerId ?? dest.BuyerId))
        //    .ForMember(dest => dest.Id, opt => opt.Ignore())
        //    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
        //    .ForMember(dest => dest.Messages, opt => opt.Ignore());
    }
}


