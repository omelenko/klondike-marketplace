using Marketplace.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Marketplace.Domain.Entities;
public class Rating : IEntity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }
    public int Service { get; private set; }
    public int DeliveryTime { get; private set; }
    public int Accuracy { get; private set; }
    public string? Comment { get; private set; } = null;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Rating() { }
    public Rating(
        Guid userId, 
        Guid productId, 
        int service, 
        int deliveryTime, 
        int accuracy, 
        string? comment
        )
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId));
        if (service > 5)
            throw new DomainException("Оцінка не може бути вищою за 5.");
        if (deliveryTime > 5)
            throw new DomainException("Оцінка не може бути вищою за 5.");
        if (accuracy > 5)
            throw new DomainException("Оцінка не може бути вищою за 5.");
        if (comment != null && comment.Length > 500)
            throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(comment));
        //validation

        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        Service = service;
        DeliveryTime = deliveryTime;
        Accuracy = accuracy;
        Comment = comment;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }
}
