namespace Marketplace.Application.Responses;

public record MessageResponse(
    Guid Id,
    Guid ChatId,
    Guid SenderId,
    string MessageText,
    bool IsRead
);