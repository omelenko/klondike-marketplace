using Marketplace.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class Review : IEntity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }
    public Guid RatingId { get; private set; }
    public Rating Rating { get; private set; }
    //ніби продукт айді вже є
    public Guid ParentId { get; private set; }
    public string Comment { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Review() { }
    public Review(
        Guid id, 
        Guid userId, 
        Guid productId, 
        Rating rating, 
        Guid parentId, 
        string comment
        )
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId));
        if (parentId == Guid.Empty)
            throw new ArgumentNullException(nameof(parentId));
        if (comment == null)
            throw new ArgumentNullException(nameof(comment));
        if (comment.Length > 500)
            throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(comment));
        //validation

        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        Rating = rating;
        ParentId = parentId;
        Comment = comment;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }
}

