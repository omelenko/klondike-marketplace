using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class UserResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public DateTime? Birthday { get; set; }
    public Role Role { get; set; }
    public string? Phone { get; set; }
    public Gender? Gender { get; set; }
    public Language? Language { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime LastSeenAt { get; set; }
    public string EmailConfirmationToken { get; set; }
    public string PasswordResetToken { get; set; }
    public DateTime EmailConfirmedAt { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public UserResponse() { }
    public UserResponse(Guid id, string username, string email, string password, DateTime birthday, Role role, string? phone, Gender? gender, Language? language, string? firstName, string? lastName, string? avatarUrl, DateTime lastSeenAt, string emailConfirmationToken, string passwordResetToken, DateTime emailConfirmedAt, bool isApproved, DateTime approvedAt, Guid approvedByUserId)
    {
        Id = id;
        Username = username;
        Email = email;
        Password = password;
        Birthday = birthday;
        Role = role;
        Phone = phone;
        Gender = gender;
        Language = language;
        FirstName = firstName;
        LastName = lastName;
        AvatarUrl = avatarUrl;
        LastSeenAt = lastSeenAt;
        EmailConfirmationToken = emailConfirmationToken;
        PasswordResetToken = passwordResetToken;
        EmailConfirmedAt = emailConfirmedAt;
        IsApproved = isApproved;
        ApprovedAt = approvedAt;
        ApprovedByUserId = approvedByUserId;
    }
}