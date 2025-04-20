using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Commands.User;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        // Mapping for creating a user (StoreUserCommand -> User)

        CreateMap<StoreUserCommand, User>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => new Email(src.Email)))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => new Password(src.Password)))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.EmailConfirmationToken, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.PasswordResetToken, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => false))  // Default to not approved
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => (Guid?)null));

        CreateMap<RegisterCommand, User>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => new Email(src.Email)))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => new Password(src.Password)))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.EmailConfirmationToken, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.PasswordResetToken, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => false))  // Default to not approved
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => (Guid?)null));

        CreateMap<User, UserResponse>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => new Email(src.Email)))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password.Value))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => src.LastSeenAt))
            .ForMember(dest => dest.EmailConfirmationToken, opt => opt.MapFrom(src => src.EmailConfirmationToken))
            .ForMember(dest => dest.PasswordResetToken, opt => opt.MapFrom(src => src.PasswordResetToken))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => src.EmailConfirmedAt))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => false))  // Default to not approved
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => (Guid?)null));
    }
}
