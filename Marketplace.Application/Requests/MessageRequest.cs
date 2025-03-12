namespace Marketplace.Application.Requests;

public record StoreMessageRequest(
    Guid ChatId,
    Guid SenderId,
    string MessageText
);

public record UpdateMessageRequest(
    //Guid Id,
    Guid? ChatId,
    Guid? SenderId,
    string? MessageText,
    bool? IsRead
);
