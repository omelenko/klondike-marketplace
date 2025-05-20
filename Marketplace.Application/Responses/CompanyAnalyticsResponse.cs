﻿using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Responses;

public class CompanyAnalyticsResponse
{
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; }
    public string CompanySlug { get; set; }
    public string CompanyImage { get; set; }
    public bool IsApproved { get; set; }
    public bool IsFeatured { get; set; }
    public int TotalProducts { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCustomers { get; set; }
    public Money TotalRevenue { get; set; }
    public Money TotalProfit { get; set; }
    public Money AverageOrderValue { get; set; }
    public double ConversionRate { get; set; }
    public Dictionary<string, Money> RevenueByMonth { get; set; }
    public Dictionary<string, Money> ProfitByMonth { get; set; }
    public Dictionary<string, int> OrdersByMonth { get; set; }
    public Dictionary<string, int> CustomersByMonth { get; set; }
    public Dictionary<string, int> ProductsByCategory { get; set; }
    public Dictionary<string, Money> RevenueByCategory { get; set; }
}
