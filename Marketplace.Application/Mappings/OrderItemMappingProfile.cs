using AutoMapper;
using Marketplace.Application.Commands.OrderItem;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class OrderItemMappingProfile : Profile
{
    public OrderItemMappingProfile()
    {
        // Мапінг для створення OrderItem (StoreOrderItemCommand -> OrderItem)
        CreateMap<StoreOrderItemCommand, OrderItem>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => new Money(src.PriceAmount, src.PriceCurrency)))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => (DateTime?)null));

        // Мапінг для оновлення OrderItem (UpdateOrderItemCommand -> OrderItem)
        //CreateMap<UpdateOrderItemCommand, OrderItem>()
        //    .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
        //    .ForMember(dest => dest.Price, opt => opt.MapFrom(src => new Money(src.PriceAmount, src.PriceCurrency)))
        //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));
    }
}
