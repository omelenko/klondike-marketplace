using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

/// <summary>
/// Detailed user response with all related data for admin view
/// </summary>
public class DetailedUserResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public DateTime? Birthday { get; set; }
    public Role Role { get; set; }
    public string RoleString { get; set; }
    public string? Phone { get; set; }
    public Gender? Gender { get; set; }
    public Language? Language { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime? EmailConfirmedAt { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public string? ApprovedByUsername { get; set; }
    public DateTime CreatedAt { get; set; }

    // Related data
    public List<UserOrderSummary> Orders { get; set; } = new();
    public List<UserCompanySummary> Companies { get; set; } = new();
    public List<UserReviewSummary> Reviews { get; set; } = new();
    public List<UserRatingSummary> Ratings { get; set; } = new();
    public UserSellerRequestSummary? SellerRequest { get; set; }
    public UserCartSummary? Cart { get; set; }
    public UserWishlistSummary? Wishlist { get; set; }
    public List<UserChatSummary> Chats { get; set; } = new();
    public List<UserNotificationSummary> RecentNotifications { get; set; } = new();

    // Statistics
    public UserStatistics Statistics { get; set; } = new();
}

public class UserOrderSummary
{
    public Guid Id { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ItemsCount { get; set; }
}

public class UserCompanySummary
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public bool IsOwner { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserReviewSummary
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserRatingSummary
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public int Value { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserSellerRequestSummary
{
    public Guid Id { get; set; }
    public string Status { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? ProcessedByUsername { get; set; }
}

public class UserCartSummary
{
    public Guid Id { get; set; }
    public int ItemsCount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class UserWishlistSummary
{
    public Guid Id { get; set; }
    public int ItemsCount { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class UserChatSummary
{
    public Guid Id { get; set; }
    public Guid OtherUserId { get; set; }
    public string OtherUsername { get; set; }
    public string UserRole { get; set; } // "Buyer" or "Seller"
    public DateTime LastMessageAt { get; set; }
    public int UnreadMessagesCount { get; set; }
}

public class UserNotificationSummary
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string? Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserStatistics
{
    public int TotalOrders { get; set; }
    public decimal TotalSpent { get; set; }
    public string Currency { get; set; } = "UAH";
    public int TotalReviews { get; set; }
    public double AverageRatingGiven { get; set; }
    public int TotalCompanies { get; set; }
    public int ActiveChats { get; set; }
    public int UnreadNotifications { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
}
