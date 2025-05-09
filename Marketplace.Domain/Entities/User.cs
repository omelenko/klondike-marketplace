using Marketplace.Domain.Exceptions;
using Marketplace.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Marketplace.Domain.Entities;
public enum Role
{
    Buyer,
    Seller,
    Moderator,
    Admin
}
public class User : IdentityUser<Guid>, IEntity
{
    public string Username
    {
        get => UserName!;
        set => UpdateUsername(value);
    }
    public Email Email { get; set; }
    public Password Password { get; set; }
    public DateTime? Birthday { get; set; }
    public Role Role { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public string? EmailConfirmationToken { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? EmailConfirmedAt { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public User ApprovedByUser { get; set; }

    public User() { }

    public User(
        Email email,
        Password password,
        Role role
        )
    {
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Password = password;
        Birthday = null;
        Role = role;
        ApprovedByUserId = null;
    }

    public void Update(
            string? username,
            Email? email,
            Password? password,
            DateTime? birthday,
            Role? role,
            DateTime? lastSeenAt,
            string? emailConfirmationToken,
            string? passwordResetToken,
            DateTime? emailConfirmedAt
        )
    {
        if (username != null) UpdateUsername(username);
        if (email != null) UpdateEmail(email);
        if (password != null) UpdatePassword(password);
        if (birthday != null) UpdateBirthday(birthday.Value);
        if (role != null) UpdateRole((Role)role);
        if (lastSeenAt != null) UpdateLastSeenAt(lastSeenAt.Value);
        if (emailConfirmationToken != null) EmailConfirmationToken = emailConfirmationToken;
        if (passwordResetToken != null) PasswordResetToken = passwordResetToken;
    }

    public void UpdateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentNullException(nameof(username));
        if (username.Length > 100) throw new ArgumentException("Ім'я не має перевищувати 100 символів.", nameof(username));
        UserName = username;
    }
    public void UpdateRole(Role role)
    {
        Role = role;
    }

    public void UpdatePassword(Password password)
    {
        Password = password;
    }

    public void UpdateEmail(Email email)
    {
        Email = email;
    }


    public void UpdateBirthday(DateTime birthday)
    {
        if (birthday > DateTime.UtcNow) throw new DomainException("Дата народження не може бути в майбутньому!");
        Birthday = birthday;
    }
    public void UpdateLastSeenAt(DateTime lastSeenAt)
    {
        if (lastSeenAt > DateTime.UtcNow) throw new DomainException("Останній вхід користувача не може бути в майбутньому!");
        LastSeenAt = lastSeenAt;
    }
    public void ConfirmEmail()
    {
        EmailConfirmed = true;
        EmailConfirmedAt = DateTime.UtcNow;
    }
    public void Approve(Guid approvedById)
    {
        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedByUserId = approvedById;
    }
}
