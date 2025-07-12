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
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Phone) ? new Phone(src.Phone) : null))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => (string?)null))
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
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => Role.Buyer)) // Default role for new registrations
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => (Phone?)null)) // Default to null for registration
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => (Gender?)null)) // Default to null for registration
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => (Language?)null)) // Default to null for registration
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => (string?)null)) // Default to null for registration
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => (string?)null)) // Default to null for registration
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.EmailConfirmationToken, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.PasswordResetToken, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => false))  // Default to not approved
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => (DateTime?)null))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => (Guid?)null));

        CreateMap<User, UserResponse>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password.Value))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone != null ? src.Phone.Value : null))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.AvatarUrl))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.AvatarUrl))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => src.LastSeenAt))
            .ForMember(dest => dest.EmailConfirmationToken, opt => opt.MapFrom(src => src.EmailConfirmationToken))
            .ForMember(dest => dest.PasswordResetToken, opt => opt.MapFrom(src => src.PasswordResetToken))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => src.EmailConfirmedAt))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => src.Birthday))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.ApprovedByUserId, opt => opt.MapFrom(src => src.ApprovedByUserId));

        // Mapping for API responses (User -> UserDto)
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone != null ? src.Phone.Value : null))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.AvatarUrl))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => src.Birthday))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => src.LastSeenAt))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.EmailConfirmed))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => src.EmailConfirmedAt))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.TopVisitedCategories, opt => opt.MapFrom(src => src.GetTopVisitedCategories(3)))
            .ForMember(dest => dest.LastCategoryVisitsReset, opt => opt.MapFrom(src => src.LastCategoryVisitsReset))
            .ForMember(dest => dest.Addresses, opt => opt.Ignore()); // Will be mapped separately if needed

        // Mapping for registration response (User -> RegisterUserDto)
        CreateMap<User, RegisterUserDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.EmailConfirmed))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved));

        // Mapping from UserResponse to RegisterUserDto
        CreateMap<UserResponse, RegisterUserDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.EmailConfirmedAt != default(DateTime)))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved));

        // Mapping from UserResponse to UserDto
        CreateMap<UserResponse, UserDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.AvatarUrl))
            .ForMember(dest => dest.Birthday, opt => opt.MapFrom(src => src.Birthday))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => src.LastSeenAt))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.EmailConfirmedAt != default(DateTime)))
            .ForMember(dest => dest.EmailConfirmedAt, opt => opt.MapFrom(src => src.EmailConfirmedAt))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved));

        // Mapping for public user profile (User -> UserPublicDto)
        CreateMap<User, UserPublicDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.LastSeenAt, opt => opt.MapFrom(src => src.LastSeenAt))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.IsApproved))
            .ForMember(dest => dest.ApprovedAt, opt => opt.MapFrom(src => src.ApprovedAt));
    }
}
