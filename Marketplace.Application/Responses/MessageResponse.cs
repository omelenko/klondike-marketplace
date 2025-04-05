namespace Marketplace.Application.Responses;

public class MessageResponse
{
    public Guid Id { get; set; }
    public Guid ChatId { get; set; }
    public Guid SenderId { get; set; }
    public string MessageText { get; set; }
    public bool IsRead { get; set; }
    public MessageResponse() { }
    public MessageResponse(Guid id, Guid chatId, Guid senderId, string messageText, bool isRead)
    {
        Id = id;
        ChatId = chatId;
        SenderId = senderId;
        MessageText = messageText;
        IsRead = isRead;
    }
}