namespace Marketplace.Domain.Entities;

/// <summary>
/// Представляє улюблений товар користувача.
/// </summary>
public class Favorite : IEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Favorite() { }

    public Favorite(
        Guid userId,
        Guid productId)
    {
        Validate(userId, productId);

        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(Guid? productId = null)
    {
        if (productId != null)
        {
            UpdateProductId(productId.Value);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId), "Ідентифікатор товару не може бути порожнім.");

        ProductId = productId;
        UpdatedAt = DateTime.UtcNow;
    }

    private void Validate(Guid userId, Guid productId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId), "Ідентифікатор користувача не може бути порожнім.");
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId), "Ідентифікатор товару не може бути порожнім.");
    }
}