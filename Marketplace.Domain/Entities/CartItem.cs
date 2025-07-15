﻿using Marketplace.Domain.Exceptions;
using Marketplace.Domain.ValueObjects;
using System.Collections.Generic;
using System.Text.Json;

namespace Marketplace.Domain.Entities;

/// <summary>
/// Представляє елемент кошика користувача.
/// </summary>
public class CartItem : IEntity
{
    private uint _quantity;
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Cart Cart { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public uint Quantity
    {
        get => _quantity;
        set => UpdateQuantity(value);
    }

    /// <summary>
    /// Атрибути товару (колір, розмір, тощо)
    /// </summary>
    public Dictionary<string, string> Attributes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private CartItem() { }

    public CartItem(
        Guid cartId,
        Guid productId,
        uint quantity,
        Dictionary<string, string> attributes = null)
    {
        ValidateCreation(cartId, productId, quantity);

        Id = Guid.NewGuid();
        CartId = cartId;
        ProductId = productId;
        Quantity = quantity;
        Attributes = attributes ?? new Dictionary<string, string>();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(uint? quantity = null, Dictionary<string, string> attributes = null)
    {
        if (quantity != null) UpdateQuantity(quantity.Value);
        if (attributes != null) UpdateAttributes(attributes);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateQuantity(uint quantity)
    {
        if (quantity == 0)
            throw new DomainException("Кількість повинна бути більшою за 0.");

        _quantity = quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateAttributes(Dictionary<string, string> attributes)
    {
        // Валідуємо атрибути
        if (attributes != null)
        {
            foreach (var kvp in attributes)
            {
                if (string.IsNullOrWhiteSpace(kvp.Key))
                {
                    throw new DomainException("Ключ атрибута не може бути порожнім");
                }

                if (string.IsNullOrWhiteSpace(kvp.Value))
                {
                    throw new DomainException($"Значення атрибута '{kvp.Key}' не може бути порожнім");
                }
            }
        }

        Attributes = attributes ?? new Dictionary<string, string>();
        UpdatedAt = DateTime.UtcNow;
    }

    private void ValidateCreation(Guid cartId, Guid productId, uint quantity)
    {
        if (cartId == Guid.Empty)
            throw new ArgumentNullException(nameof(cartId), "Ідентифікатор кошика не може бути порожнім.");
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId), "Ідентифікатор товару не може бути порожнім.");
        if (quantity == 0)
            throw new DomainException("Кількість повинна бути більшою за 0.");
    }
}
