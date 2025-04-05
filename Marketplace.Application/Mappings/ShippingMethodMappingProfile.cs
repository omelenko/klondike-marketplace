using AutoMapper;
using Marketplace.Application.Commands.ShippingMethod;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class ShippingMethodMappingProfile : Profile
{
    public ShippingMethodMappingProfile()
    {
        // Mapping for creating a shipping method (StoreShippingMethodCommand -> ShippingMethod)
        CreateMap<StoreShippingMethodCommand, ShippingMethod>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => new Money(src.PriceAmount, src.PriceCurrency)))
            .ForMember(dest => dest.EstimatedDays, opt => opt.MapFrom(src => src.EstimatedDays))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));


        CreateMap<ShippingMethod, ShippingMethodResponse>()
            .ForMember(dest => dest.PriceAmount, opt => opt.MapFrom(src => src.Price.Amount))
            .ForMember(dest => dest.PriceCurrency, opt => opt.MapFrom(src => src.Price.Currency))
            .ForMember(dest => dest.EstimatedDays, opt => opt.MapFrom(src => src.EstimatedDays))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
    }
}
