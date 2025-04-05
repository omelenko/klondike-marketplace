using AutoMapper;
using Marketplace.Application.Commands.Order;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        // Мапінг для створення замовлення (StoreOrderCommand -> Order)
        CreateMap<StoreOrderCommand, Order>()
            .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => new Money(src.TotalPriceAmount, src.TotalPriceCurrency)))
            .ForMember(dest => dest.ShippingAddressId, opt => opt.MapFrom(src => src.ShippingAddressId))
            .ForMember(dest => dest.ShippingMethodId, opt => opt.MapFrom(src => src.ShippingMethodId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

        CreateMap<Order, OrderResponse>()
            .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.TotalPriceAmount, opt => opt.MapFrom(src => src.TotalPrice.Amount))
            .ForMember(dest => dest.TotalPriceCurrency, opt => opt.MapFrom(src => src.TotalPrice.Currency))
            .ForMember(dest => dest.ShippingAddressId, opt => opt.MapFrom(src => src.ShippingAddressId))
            .ForMember(dest => dest.ShippingMethodId, opt => opt.MapFrom(src => src.ShippingMethodId));

        // Мапінг для оновлення замовлення (UpdateOrderCommand -> Order)
        //CreateMap<UpdateOrderCommand, Order>()
        //    .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => new Money(src.TotalPriceAmount, src.TotalPriceCurrency)))
        //    .ForMember(dest => dest.ShippingAddressId, opt => opt.MapFrom(src => src.ShippingAddressId))
        //    .ForMember(dest => dest.ShippingMethodId, opt => opt.MapFrom(src => src.ShippingMethodId));
    }
}
