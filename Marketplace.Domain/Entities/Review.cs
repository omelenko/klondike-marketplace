namespace Marketplace.Domain.Entities;

public class Review : IEntity
{
    private string _comment;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public Guid RatingId { get; set; }
    public Rating Rating { get; set; }
    public Guid? ParentId { get; set; }
    public string Comment
    {
        get => _comment;
        set => UpdateComment(value);
    }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Review() { }

    public Review(
        Guid userId,
        Guid productId,
        Rating rating,
        Guid? parentId,
        string comment
    )
    {
        ValidateCreation(userId, productId, parentId, comment);

        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        Rating = rating;
        ParentId = parentId;
        Comment = comment;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(
        string? comment = null
    )
    {
        if (comment != null) UpdateComment(comment);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateComment(string comment)
    {
        if (comment.Length > 500) throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(comment));
        _comment = comment;
        UpdatedAt = DateTime.UtcNow;
    }

    private void ValidateCreation(
        Guid userId,
        Guid productId,
        Guid? parentId,
        string comment
    )
    {
        if (userId == Guid.Empty) throw new ArgumentNullException(nameof(userId));
        if (productId == Guid.Empty) throw new ArgumentNullException(nameof(productId));
        if (parentId.HasValue && parentId.Value == Guid.Empty) throw new ArgumentException("Якщо вказано батьківський відгук, його ID не може бути порожнім.", nameof(parentId));
        if (comment == null) throw new ArgumentNullException(nameof(comment));
        if (comment.Length > 500) throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(comment));
    }
}
