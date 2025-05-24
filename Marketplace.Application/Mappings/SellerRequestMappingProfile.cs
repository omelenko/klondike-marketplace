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
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.Company, opt => opt.MapFrom(src => src.Company))
            .ForMember(dest => dest.AdditionalInformation, opt => opt.MapFrom(src => src.AdditionalInformation))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUser, opt => opt.MapFrom(src => src.ApprovedByUser))
            .ForMember(dest => dest.RejectedAt, opt => opt.MapFrom(src => src.RejectedAt))
            .ForMember(dest => dest.RejectedByUser, opt => opt.MapFrom(src => src.RejectedByUser))
            .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(src => src.RejectionReason))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<SellerRequest, DetailedSellerRequestResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.Company, opt => opt.MapFrom(src => src.Company))
            .ForMember(dest => dest.AdditionalInformation, opt => opt.MapFrom(src => src.AdditionalInformation))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUser, opt => opt.MapFrom(src => src.ApprovedByUser))
            .ForMember(dest => dest.RejectedAt, opt => opt.MapFrom(src => src.RejectedAt))
            .ForMember(dest => dest.RejectedByUser, opt => opt.MapFrom(src => src.RejectedByUser))
            .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(src => src.RejectionReason))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));



        CreateMap<Company, CompanyDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image != null ? src.Image.Value : null))
            .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail.Value))
            .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone.Value))
            .ForMember(dest => dest.AddressRegion, opt => opt.MapFrom(src => src.Address.Region))
            .ForMember(dest => dest.AddressStreet, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.AddressCity, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.AddressPostalCode, opt => opt.MapFrom(src => src.Address.PostalCode))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved))
            .ForMember(dest => dest.IsFeatured, opt => opt.MapFrom(src => src.IsFeatured))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => src.ApprovedByUserId));
    }
}
