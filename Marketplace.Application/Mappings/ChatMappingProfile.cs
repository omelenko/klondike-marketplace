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
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Messages, opt => opt.MapFrom(src => new List<Message>()));

        CreateMap<Chat, ChatResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.SellerId, opt => opt.MapFrom(src => src.SellerId))
            .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller != null ? src.Seller.Username : "Unknown"))
            .ForMember(dest => dest.BuyerId, opt => opt.MapFrom(src => src.BuyerId))
            .ForMember(dest => dest.BuyerName, opt => opt.MapFrom(src => src.Buyer != null ? src.Buyer.Username : "Unknown"))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company != null ? src.Company.Name : "No Company"))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.MessageCount, opt => opt.MapFrom(src => src.Messages != null ? src.Messages.Count : 0))
            .ForMember(dest => dest.LastMessageAt, opt => opt.MapFrom(src => src.Messages != null && src.Messages.Any() ? src.Messages.OrderByDescending(m => m.CreatedAt).First().CreatedAt : (DateTime?)null))
            .ForMember(dest => dest.LastMessageText, opt => opt.MapFrom(src => src.Messages != null && src.Messages.Any() ? src.Messages.OrderByDescending(m => m.CreatedAt).First().MessageText : "No messages"));

        //CreateMap<UpdateChatCommand, Chat>()
        //    .ForMember(dest => dest.SellerId, opt => opt.MapFrom(src => src.SellerId ?? dest.SellerId))
        //    .ForMember(dest => dest.BuyerId, opt => opt.MapFrom(src => src.BuyerId ?? dest.BuyerId))
        //    .ForMember(dest => dest.Id, opt => opt.Ignore())
        //    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
        //    .ForMember(dest => dest.Messages, opt => opt.Ignore());
    }
}


