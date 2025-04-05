using AutoMapper;
using Marketplace.Application.Commands.Coupon;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

public class CouponMappingProfile : Profile
{
    public CouponMappingProfile()
    {
        CreateMap<StoreCouponCommand, Coupon>()
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
            .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Discount))
            .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.DiscountType))
            .ForMember(dest => dest.UsageLimit, opt => opt.MapFrom(src => src.UsageLimit))
            .ForMember(dest => dest.ExpiresAt, opt => opt.MapFrom(src => src.ExpiresAt))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<Coupon, CouponResponse>()
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
            .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Discount))
            .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.DiscountType))
            .ForMember(dest => dest.UsageLimit, opt => opt.MapFrom(src => src.UsageLimit))
            .ForMember(dest => dest.ExpiresAt, opt => opt.MapFrom(src => src.ExpiresAt));

        // Мапінг для оновлення Coupon (UpdateCouponCommand -> Coupon)
        //CreateMap<UpdateCouponCommand, Coupon>()
        //    .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code ?? dest.Code))
        //    .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Discount ?? dest.Discount))
        //    .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.DiscountType ?? dest.DiscountType))
        //    .ForMember(dest => dest.UsageLimit, opt => opt.MapFrom(src => src.UsageLimit ?? dest.UsageLimit))
        //    .ForMember(dest => dest.ExpiresAt, opt => opt.MapFrom(src => src.ExpiresAt ?? dest.ExpiresAt))
        //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
    }
}
