using MediatR;

namespace Marketplace.Application.Commands.Chat;

public record StoreChatCommand(
    Guid SellerId,
    Guid BuyerId,
    Guid? CompanyId
) : IRequest<Guid>;
