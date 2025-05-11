using AutoMapper;
using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class SellerRequestMappingProfile : Profile
{
    public SellerRequestMappingProfile()
    {
        CreateMap<StoreSellerRequestCommand, SellerRequest>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.AdditionalInformation, opt => opt.MapFrom(src => src.AdditionalInfo))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

        CreateMap<SellerRequest, SellerRequestResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.AdditionalInformation, opt => opt.MapFrom(src => src.AdditionalInformation))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUser, opt => opt.MapFrom(src => src.ApprovedByUser))
            .ForMember(dest => dest.RejectedAt, opt => opt.MapFrom(src => src.RejectedAt))
            .ForMember(dest => dest.RejectedByUser, opt => opt.MapFrom(src => src.RejectedByUser))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
    }
}
