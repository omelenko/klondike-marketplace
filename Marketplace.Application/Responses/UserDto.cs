﻿using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

/// <summary>
/// Data Transfer Object for User entity with properly formatted properties
/// Used for API responses to ensure proper serialization
/// </summary>
public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public Role Role { get; set; }
    public string? Phone { get; set; }
    public Gender? Gender { get; set; }
    public Language? Language { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? Birthday { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime? EmailConfirmedAt { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<AddressResponse> Addresses { get; set; } = new List<AddressResponse>();

    // Топ-3 найбільш відвідувані категорії для рекомендацій
    public List<Guid> TopVisitedCategories { get; set; } = new List<Guid>();
    public DateTime? LastCategoryVisitsReset { get; set; }
}
