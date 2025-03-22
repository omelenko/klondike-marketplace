using AutoMapper;
using Marketplace.Application.Commands.Order;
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

        // Мапінг для оновлення замовлення (UpdateOrderCommand -> Order)
        //CreateMap<UpdateOrderCommand, Order>()
        //    .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => new Money(src.TotalPriceAmount, src.TotalPriceCurrency)))
        //    .ForMember(dest => dest.ShippingAddressId, opt => opt.MapFrom(src => src.ShippingAddressId))
        //    .ForMember(dest => dest.ShippingMethodId, opt => opt.MapFrom(src => src.ShippingMethodId));
    }
}
