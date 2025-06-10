using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.Entities;

public class OrderNote : IEntity
{
    private string _content;
    private string _createdBy;

    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
    public string Content
    {
        get => _content;
        set => UpdateContent(value);
    }
    public string CreatedBy
    {
        get => _createdBy;
        set => UpdateCreatedBy(value);
    }
    public DateTime CreatedAt { get; set; }

    private OrderNote() { } // For EF Core

    public OrderNote(
        Guid orderId,
        string content,
        string createdBy
    )
    {
        ValidateCreation(orderId, content, createdBy);

        Id = Guid.NewGuid();
        OrderId = orderId;
        Content = content;
        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string? content = null,
        string? createdBy = null
    )
    {
        if (content != null) UpdateContent(content);
        if (createdBy != null) UpdateCreatedBy(createdBy);
    }

    private void ValidateCreation(Guid orderId, string content, string createdBy)
    {
        if (orderId == Guid.Empty)
            throw new DomainException("Order ID cannot be empty.");

        ValidateContent(content);
        ValidateCreatedBy(createdBy);
    }

    private void UpdateContent(string content)
    {
        ValidateContent(content);
        _content = content;
    }

    private void UpdateCreatedBy(string createdBy)
    {
        ValidateCreatedBy(createdBy);
        _createdBy = createdBy;
    }

    private static void ValidateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Note content cannot be empty.");

        if (content.Length > 1000)
            throw new DomainException("Note content cannot exceed 1000 characters.");
    }

    private static void ValidateCreatedBy(string createdBy)
    {
        if (string.IsNullOrWhiteSpace(createdBy))
            throw new DomainException("Created by cannot be empty.");

        if (createdBy.Length > 100)
            throw new DomainException("Created by cannot exceed 100 characters.");
    }
}
