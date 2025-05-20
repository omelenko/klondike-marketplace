﻿namespace Marketplace.Domain.Entities;

/// <summary>
/// Представляє кошик користувача.
/// </summary>
public class Cart : IEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Cart() { }

    public Cart(Guid userId)
    {
        Validate(userId);

        Id = Guid.NewGuid();
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    private void Validate(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId), "Ідентифікатор користувача не може бути порожнім.");
    }
}
