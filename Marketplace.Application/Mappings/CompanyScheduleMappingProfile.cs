using AutoMapper;
using Marketplace.Application.Commands.CompanySchedule;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

public class CompanyScheduleMappingProfile : Profile
{
    public CompanyScheduleMappingProfile()
    {
        CreateMap<StoreCompanyScheduleCommand, CompanySchedule>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.OpenTime, opt => opt.MapFrom(src => src.OpenTime))
            .ForMember(dest => dest.CloseTime, opt => opt.MapFrom(src => src.CloseTime))
            .ForMember(dest => dest.IsClosed, opt => opt.MapFrom(src => src.IsClosed))
            .ForMember(dest => dest.Day, opt => opt.MapFrom(src => src.Day));


        CreateMap<CompanySchedule, CompanyScheduleResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.OpenTime, opt => opt.MapFrom(src => src.OpenTime))
            .ForMember(dest => dest.CloseTime, opt => opt.MapFrom(src => src.CloseTime))
            .ForMember(dest => dest.IsClosed, opt => opt.MapFrom(src => src.IsClosed))
            .ForMember(dest => dest.Day, opt => opt.MapFrom(src => src.Day));

        // Мапінг для оновлення графіка компанії (UpdateCompanyScheduleCommand -> CompanySchedule)
        //CreateMap<UpdateCompanyScheduleCommand, CompanySchedule>()
        //    .ForMember(dest => dest.OpenTime, opt => opt.MapFrom(src => src.OpenTime ?? dest.OpenTime))
        //    .ForMember(dest => dest.CloseTime, opt => opt.MapFrom(src => src.CloseTime ?? dest.CloseTime))
        //    .ForMember(dest => dest.IsClosed, opt => opt.MapFrom(src => src.IsClosed ?? dest.IsClosed))
        //    .ForMember(dest => dest.Day, opt => opt.MapFrom(src => src.Day ?? dest.Day));
    }
}
