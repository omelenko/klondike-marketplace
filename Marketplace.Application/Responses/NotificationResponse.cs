namespace Marketplace.Application.Responses;

public class NotificationResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; }
    public bool IsRead { get; set; }

    public NotificationResponse() { }
    public NotificationResponse(Guid id, Guid userId, string title, bool isRead)
    {
        Id = id;
        UserId = userId;
        Title = title;
        IsRead = isRead;
    }
}