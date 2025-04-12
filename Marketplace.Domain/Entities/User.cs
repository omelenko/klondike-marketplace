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
    public Email Email { get; private set; }
    public Password Password { get; private set; }
    public DateTime? Birthday { get; private set; }
    public Role Role { get; private set; }
    public bool IsApproved { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public User ApprovedByUser { get; private set; }

    private User() { }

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
        string? username = null,
        Email? email = null,
        Password? password = null,
        Role? role = null
        )
    {
        if (username != null) UpdateUsername(username);
        if (email != null) UpdateEmail(email);
        if (password != null) UpdatePassword(password);
        if (role != null) UpdateRole((Role)role);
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
        Birthday = birthday;
    }
    public void Approve(Guid approvedById)
    {
        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedByUserId = approvedById;
    }
}
