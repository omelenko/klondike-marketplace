﻿using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Responses;

public class ProductAnalyticsResponse
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int FeaturedProducts { get; set; }
    public int ApprovedProducts { get; set; }
    public int PendingApprovalProducts { get; set; }
    public Dictionary<string, int> ProductsByCategory { get; set; }
    public List<TopProductResponse> TopSellingProducts { get; set; }
    public List<TopProductResponse> TopViewedProducts { get; set; }
    public List<TopProductResponse> TopRatedProducts { get; set; }
}

public class TopProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Image { get; set; }
    public Money Price { get; set; }
    public int Quantity { get; set; }
    public double Rating { get; set; }
    public int Views { get; set; }
    public int Sales { get; set; }
    public string CategoryName { get; set; }
}
