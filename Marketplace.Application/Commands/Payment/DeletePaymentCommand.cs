using MediatR;

namespace Marketplace.Application.Commands.Payment;

public record DeletePaymentCommand(Guid Id) : IRequest<bool>;
