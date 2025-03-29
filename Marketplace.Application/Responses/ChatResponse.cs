namespace Marketplace.Application.Responses;

public record ChatResponse(
    Guid Id,
    Guid SellerId,
    Guid BuyerId,
    Guid CompanyId
);