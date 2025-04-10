using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class UserResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public DateTime Birthday { get; set; }
    public Role Role { get; set; }
    public bool IsApproved { get; set; }
    public DateTime ApprovedAt { get; set; }
    public Guid ApprovedByUserId { get; set; }
    public UserResponse() { }
    public UserResponse(Guid id, string username, string email, string password, DateTime birthday, Role role, bool isApproved, DateTime approvedAt, Guid approvedByUserId)
    {
        Id = id;
        Username = username;
        Email = email;
        Password = password;
        Birthday = birthday;
        Role = role;
        IsApproved = isApproved;
        ApprovedAt = approvedAt;
        ApprovedByUserId = approvedByUserId;
    }
}