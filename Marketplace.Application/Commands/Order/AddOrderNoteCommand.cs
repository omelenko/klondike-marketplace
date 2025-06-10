using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public record AddOrderNoteCommand(
    Guid OrderId,
    string Note,
    Guid? CreatedByUserId = null
) : IRequest<OrderNoteResponse?>;
