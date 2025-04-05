using AutoMapper;
using Marketplace.Application.Commands.OrderCoupon;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

public class OrderCouponMappingProfile : Profile
{
    public OrderCouponMappingProfile()
    {
        CreateMap<StoreOrderCouponCommand, OrderCoupon>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.CouponId, opt => opt.MapFrom(src => src.CouponId));

        CreateMap<OrderCoupon, OrderCouponResponse>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.CouponId, opt => opt.MapFrom(src => src.CouponId));

        // Мапінг для оновлення OrderCoupon (UpdateOrderCouponCommand -> OrderCoupon)
        //CreateMap<UpdateOrderCouponCommand, OrderCoupon>()
        //    .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
        //    .ForMember(dest => dest.CouponId, opt => opt.MapFrom(src => src.CouponId));
    }
}
