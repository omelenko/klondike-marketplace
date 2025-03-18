using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.Payment;

public record UpdatePaymentCommand(
    Guid Id,
    PaymentMethod? PaymentMethod,
    string? AmountCurrency,
    string? AmountAmount,
    PaymentStatus? Status
);

