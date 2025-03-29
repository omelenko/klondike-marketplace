namespace Marketplace.Application.Responses;

public record NotificationResponse(
    Guid Id,
    Guid UserId,
    string Title,
    bool IsRead
);