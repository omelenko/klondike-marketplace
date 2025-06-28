using AutoMapper;
using Marketplace.Application.Commands.Category;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        // Мапінг для створення категорії (StoreCategoryRequest -> Category)
        CreateMap<StoreCategoryCommand, Category>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => new Slug(src.Slug)))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.Image) ? new Url(src.Image) : null))
            .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
            .ForMember(dest => dest.Meta, opt => opt.MapFrom(src =>
                new Meta(src.MetaTitle, src.MetaDescription, !string.IsNullOrWhiteSpace(src.MetaImage) ? new Url(src.MetaImage) : null)));

        CreateMap<Category, CategoryResponse>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image != null ? src.Image.Value : null))
            .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId == Guid.Empty ? null : src.ParentId))
            .ForMember(dest => dest.MetaTitle, opt => opt.MapFrom(src => src.Meta.Title))
            .ForMember(dest => dest.MetaImage, opt => opt.MapFrom(src => src.Meta.Image != null ? src.Meta.Image.Value : null))
            .ForMember(dest => dest.MetaDescription, opt => opt.MapFrom(src => src.Meta.Description))
            .ForMember(dest => dest.ProductCount, opt => opt.Ignore()); // Will be set manually in query handler

        CreateMap<Category, CategoryTreeResponse>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image != null ? src.Image.Value : null))
            .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId == Guid.Empty ? null : src.ParentId))
            .ForMember(dest => dest.Children, opt => opt.Ignore())
            .ForMember(dest => dest.Level, opt => opt.Ignore())
            .ForMember(dest => dest.ProductCount, opt => opt.Ignore());

    }
}

