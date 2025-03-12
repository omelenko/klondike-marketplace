namespace Marketplace.Application.Requests;

public record StoreChatRequest(
    Guid SellerId,
    Guid BuyerId,
    Guid? CompanyId
);

public record UpdateChatRequest(
    //Guid? Id,
    Guid? SellerId,
    Guid? BuyerId,
    Guid? CompanyId
);