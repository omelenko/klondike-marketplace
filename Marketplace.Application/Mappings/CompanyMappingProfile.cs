using AutoMapper;
using Marketplace.Application.Commands.Company;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

public class CompanyMappingProfile : Profile
{
    public CompanyMappingProfile()
    {
        CreateMap<StoreCompanyCommand, Company>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => new Slug(src.Slug)))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ImageUrl) ? new Url(src.ImageUrl) : null))
            .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => new Email(src.ContactEmail)))
            .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => new Phone(src.ContactPhone)))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new AddressVO(src.AddressRegion, src.AddressCity, src.AddressStreet, src.AddressPostalCode)))
            .ForMember(dest => dest.Meta, opt => opt.MapFrom(src => new Meta(src.MetaTitle, src.MetaDescription, src.MetaImage != null ? new Url(src.MetaImage) : null)))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => (Guid?)null));

        CreateMap<Company, CompanyResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id)) // Виправлено: використовуємо існуючий Id
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image != null ? src.Image.Value : null))
            .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail.Value))
            .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone.Value))
            .ForMember(dest => dest.AddressRegion, opt => opt.MapFrom(src => src.Address.Region))
            .ForMember(dest => dest.AddressCity, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.AddressStreet, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.AddressPostalCode, opt => opt.MapFrom(src => src.Address.PostalCode))
            .ForMember(dest => dest.MetaTitle, opt => opt.MapFrom(src => src.Meta.Title))
            .ForMember(dest => dest.MetaImage, opt => opt.MapFrom(src => src.Meta.Image != null ? src.Meta.Image.Value : null))
            .ForMember(dest => dest.MetaDescription, opt => opt.MapFrom(src => src.Meta.Description))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.ApprovedAt.HasValue))
            .ForMember(dest => dest.IsFeatured, opt => opt.MapFrom(src => src.IsFeatured))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => src.ApprovedByUserId));

        CreateMap<Company, DetailedCompanyResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image != null ? src.Image.Value : null))
            .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail.Value))
            .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone.Value))
            .ForMember(dest => dest.AddressRegion, opt => opt.MapFrom(src => src.Address.Region))
            .ForMember(dest => dest.AddressCity, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.AddressStreet, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.AddressPostalCode, opt => opt.MapFrom(src => src.Address.PostalCode))
            .ForMember(dest => dest.MetaTitle, opt => opt.MapFrom(src => src.Meta.Title))
            .ForMember(dest => dest.MetaImage, opt => opt.MapFrom(src => src.Meta.Image != null ? src.Meta.Image.Value : null))
            .ForMember(dest => dest.MetaDescription, opt => opt.MapFrom(src => src.Meta.Description))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.ApprovedAt.HasValue))
            .ForMember(dest => dest.IsFeatured, opt => opt.MapFrom(src => src.IsFeatured))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => src.ApprovedByUserId))
            .ForMember(dest => dest.Finance, opt => opt.Ignore()) // Заповнюється окремо
            .ForMember(dest => dest.Schedule, opt => opt.Ignore()); // Заповнюється окремо

        //CreateMap<UpdateCompanyCommand, Company>()
        //    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? dest.Name))
        //    .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug ?? dest.Slug))
        //    .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? dest.Description))
        //    .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image ?? dest.Image))
        //    .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail ?? dest.ContactEmail))
        //    .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone ?? dest.ContactPhone))
        //    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new AddressVO(
        //        src.AddressRegion ?? dest.Address.Region,
        //        src.AddressCity ?? dest.Address.City,
        //        src.AddressStreet ?? dest.Address.Street,
        //        src.AddressPostalCode ?? dest.Address.PostalCode)))
        //    .ForMember(dest => dest.Meta, opt => opt.MapFrom(src => new Meta(
        //        src.MetaTitle ?? dest.Meta.Title,
        //        src.MetaDescription ?? dest.Meta.Description,
        //        src.MetaImage ?? dest.Meta.Image)))
        //    .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => dest.IsApproved)) // Дата схвалення не змінюється
        //    .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => dest.ApprovedAt)) // Дата схвалення не змінюється
        //    .ForMember(dest => dest.ApprovedById, opt => opt.MapFrom(src => dest.ApprovedById)); // Автор схвалення не змінюється
    }
}
