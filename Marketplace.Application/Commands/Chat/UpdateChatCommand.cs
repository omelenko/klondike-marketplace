using MediatR;

namespace Marketplace.Application.Commands.Chat;

public record UpdateChatCommand(
    Guid Id,
    Guid? SellerId,
    Guid? BuyerId,
    Guid? CompanyId
) : IRequest<Unit>;