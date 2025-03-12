namespace Marketplace.Application.Requests;

public record StoreNotificationRequest(
    Guid UserId,
    string Title
);

public record UpdateNotificationRequest(
    //Guid Id,
    Guid? UserId,
    string? Title,
    bool? IsRead
);
