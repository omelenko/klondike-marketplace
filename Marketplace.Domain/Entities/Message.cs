namespace Marketplace.Domain.Entities;

public class Message : IEntity
{
    private string _messageText;
    public Guid Id { get; set; }
    public Guid ChatId { get; set; }
    public Chat Chat { get; set; }
    public Guid SenderId { get; set; }
    public User Sender { get; set; }
    public string MessageText
    {
        get => _messageText;
        set => UpdateMessageText(value);
    }
    public bool IsRead { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    private Message() { } // Для EF Core

    public Message(
        Guid chatId,
        Guid senderId,
        string messageText
    )
    {
        ValidateCreation(chatId, senderId, messageText);

        Id = Guid.NewGuid();
        ChatId = chatId;
        SenderId = senderId;
        MessageText = messageText;
        IsRead = false;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(
        string? messageText = null
    )
    {
        if (messageText != null) UpdateMessageText(messageText);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Read()
    {
        IsRead = true;
    }

    public void UpdateMessageText(string messageText)
    {
        if (string.IsNullOrWhiteSpace(messageText)) throw new ArgumentNullException(nameof(messageText));
        if (messageText.Length > 1000) throw new ArgumentException("Довжина повідомлення не має перевищувати 1000 символів.", nameof(messageText));
        _messageText = messageText;
    }

    private void ValidateCreation(Guid chatId, Guid senderId, string messageText)
    {
        if (chatId == Guid.Empty) throw new ArgumentNullException(nameof(chatId));
        if (senderId == Guid.Empty) throw new ArgumentNullException(nameof(senderId));
        if (string.IsNullOrWhiteSpace(messageText)) throw new ArgumentNullException(nameof(messageText));
        if (messageText.Length > 1000) throw new ArgumentException("Довжина повідомлення не має перевищувати 1000 символів.", nameof(messageText));
    }
}
