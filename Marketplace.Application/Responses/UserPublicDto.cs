﻿using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

/// <summary>
/// Data Transfer Object for User public profile
/// Contains only information that should be publicly visible
/// </summary>
public class UserPublicDto
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public Role Role { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
}
