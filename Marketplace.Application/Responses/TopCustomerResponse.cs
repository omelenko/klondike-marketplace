﻿using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Responses;

public class TopCustomerResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public int OrderCount { get; set; }
    public Money TotalSpent { get; set; }
    public DateTime LastOrderDate { get; set; }
}
