﻿using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

/// <summary>
/// Data Transfer Object for User registration response
/// Contains only essential information needed after registration
/// </summary>
public class RegisterUserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public Role Role { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool IsApproved { get; set; }
}
