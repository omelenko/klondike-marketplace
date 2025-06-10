namespace Marketplace.Application.Responses;

public class MessageResponse
{
    public Guid Id { get; set; }
    public Guid ChatId { get; set; }
    public Guid SenderId { get; set; }
    public string SenderName { get; set; }
    public string MessageText { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public MessageResponse() { }

    public MessageResponse(Guid id, Guid chatId, Guid senderId, string senderName, string messageText,
        bool isRead, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        ChatId = chatId;
        SenderId = senderId;
        SenderName = senderName ?? "Unknown";
        MessageText = messageText;
        IsRead = isRead;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}