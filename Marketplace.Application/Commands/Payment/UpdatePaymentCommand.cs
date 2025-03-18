using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public record UpdatePaymentCommand(
    Guid Id,
    PaymentMethod? PaymentMethod,
    string? AmountCurrency,
    string? AmountAmount,
    PaymentStatus? Status
) : IRequest<Unit>;