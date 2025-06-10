using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.Entities;

public class Rating : IEntity
{
    private int _service;
    private int _deliveryTime;
    private int _accuracy;
    private string? _comment;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public int Service
    {
        get => _service;
        set => UpdateService(value);
    }
    public int DeliveryTime
    {
        get => _deliveryTime;
        set => UpdateDeliveryTime(value);
    }
    public int Accuracy
    {
        get => _accuracy;
        set => UpdateAccuracy(value);
    }
    public string? Comment
    {
        get => _comment;
        set => UpdateComment(value);
    }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Rating() { }

    public Rating(
        Guid userId,
        Guid productId,
        int service,
        int deliveryTime,
        int accuracy,
        string? comment
    )
    {
        ValidateCreation(userId, productId, service, deliveryTime, accuracy, comment);

        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        Service = service;
        DeliveryTime = deliveryTime;
        Accuracy = accuracy;
        Comment = comment;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(
        int? service = null,
        int? deliveryTime = null,
        int? accuracy = null,
        string? comment = null)
    {
        if (service.HasValue) UpdateService(service.Value);
        if (deliveryTime.HasValue) UpdateDeliveryTime(deliveryTime.Value);
        if (accuracy.HasValue) UpdateAccuracy(accuracy.Value);
        if (comment != null) UpdateComment(comment);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateService(int service)
    {
        if (service < 1) throw new DomainException("Оцінка не може бути меншою за 1.");
        if (service > 5) throw new DomainException("Оцінка не може бути вищою за 5.");
        _service = service;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDeliveryTime(int deliveryTime)
    {
        if (deliveryTime < 1) throw new DomainException("Оцінка не може бути меншою за 1.");
        if (deliveryTime > 5) throw new DomainException("Оцінка не може бути вищою за 5.");
        _deliveryTime = deliveryTime;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateAccuracy(int accuracy)
    {
        if (accuracy < 1) throw new DomainException("Оцінка не може бути меншою за 1.");
        if (accuracy > 5) throw new DomainException("Оцінка не може бути вищою за 5.");
        _accuracy = accuracy;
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
        int service,
        int deliveryTime,
        int accuracy,
        string? comment
    )
    {
        if (userId == Guid.Empty) throw new ArgumentNullException(nameof(userId));
        if (productId == Guid.Empty) throw new ArgumentNullException(nameof(productId));
        if (service < 1) throw new DomainException("Оцінка не може бути меншою за 1.");
        if (service > 5) throw new DomainException("Оцінка не може бути вищою за 5.");
        if (deliveryTime < 1) throw new DomainException("Оцінка не може бути меншою за 1.");
        if (deliveryTime > 5) throw new DomainException("Оцінка не може бути вищою за 5.");
        if (accuracy < 1) throw new DomainException("Оцінка не може бути меншою за 1.");
        if (accuracy > 5) throw new DomainException("Оцінка не може бути вищою за 5.");
        if (comment != null && comment.Length > 500) throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(comment));
    }
}
