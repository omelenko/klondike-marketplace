﻿namespace Marketplace.Application.Responses;

public class CartResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CartItemResponse> Items { get; set; } = new List<CartItemResponse>();
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; }

    public CartResponse() { }

    public CartResponse(Guid id, Guid userId, DateTime createdAt, DateTime? updatedAt, List<CartItemResponse> items, decimal totalPrice, string currency)
    {
        Id = id;
        UserId = userId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Items = items;
        TotalPrice = totalPrice;
        Currency = currency;
    }
}
