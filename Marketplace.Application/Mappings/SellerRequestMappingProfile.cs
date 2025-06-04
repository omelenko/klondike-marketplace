using AutoMapper;
using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class SellerRequestMappingProfile : Profile
{
    public SellerRequestMappingProfile()
    {
        // Mapping для SellerRequest -> SellerRequestResponse
        CreateMap<SellerRequest, SellerRequestResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.CompanyRequestData, opt => opt.MapFrom(src => src.CompanyRequestData))
            .ForMember(dest => dest.FinanceRequestData, opt => opt.MapFrom(src => src.FinanceRequestData))
            .ForMember(dest => dest.ScheduleRequestData, opt => opt.MapFrom(src => src.ScheduleRequestData))
            .ForMember(dest => dest.AdditionalInformation, opt => opt.MapFrom(src => src.AdditionalInformation))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUser, opt => opt.MapFrom(src => src.ApprovedByUser))
            .ForMember(dest => dest.RejectedAt, opt => opt.MapFrom(src => src.RejectedAt))
            .ForMember(dest => dest.RejectedByUser, opt => opt.MapFrom(src => src.RejectedByUser))
            .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(src => src.RejectionReason))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

        // Mapping для SellerRequest -> DetailedSellerRequestResponse
        CreateMap<SellerRequest, DetailedSellerRequestResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.CompanyRequestData, opt => opt.MapFrom(src => src.CompanyRequestData))
            .ForMember(dest => dest.FinanceRequestData, opt => opt.MapFrom(src => src.FinanceRequestData))
            .ForMember(dest => dest.ScheduleRequestData, opt => opt.MapFrom(src => src.ScheduleRequestData))
            .ForMember(dest => dest.AdditionalInformation, opt => opt.MapFrom(src => src.AdditionalInformation))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUser, opt => opt.MapFrom(src => src.ApprovedByUser))
            .ForMember(dest => dest.RejectedAt, opt => opt.MapFrom(src => src.RejectedAt))
            .ForMember(dest => dest.RejectedByUser, opt => opt.MapFrom(src => src.RejectedByUser))
            .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(src => src.RejectionReason))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

        // Mapping для Value Objects
        CreateMap<Domain.ValueObjects.CompanyRequestData, CompanyRequestDataDto>();
        CreateMap<Domain.ValueObjects.FinanceRequestData, FinanceRequestDataDto>();
        CreateMap<Domain.ValueObjects.ScheduleRequestData, ScheduleRequestDataDto>();
        CreateMap<Domain.ValueObjects.DayScheduleData, DayScheduleDataDto>()
            .ForMember(dest => dest.Day, opt => opt.MapFrom(src => src.Day.ToString()));

        // UserDto маппінг вже існує в UserMappingProfile, тому не дублюємо його тут
    }
}
