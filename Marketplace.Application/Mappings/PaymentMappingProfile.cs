using AutoMapper;
using Marketplace.Application.Commands.Payment;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class PaymentMappingProfile : Profile
{
    public PaymentMappingProfile()
    {
        // Мапінг для створення платежу (StorePaymentCommand -> Payment)
        CreateMap<StorePaymentCommand, Payment>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => new Money(src.AmountAmount, src.AmountCurrency)))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());  // Не мапимо UpdatedAt, бо воно буде null при створенні.


        CreateMap<Payment, PaymentResponse>()
            .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod))
            .ForMember(dest => dest.AmountAmount, opt => opt.MapFrom(src => src.Amount.Amount))
            .ForMember(dest => dest.AmountCurrency, opt => opt.MapFrom(src => src.Amount.Currency))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

        // Мапінг для оновлення платежу (UpdatePaymentCommand -> Payment)
        //CreateMap<UpdatePaymentCommand, Payment>()
        //    .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => new Money(src.Amount, src.Currency)))
        //    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
        //    .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod));
    }
}
