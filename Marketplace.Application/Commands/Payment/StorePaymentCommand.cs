using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.Payment;

public record StorePaymentCommand(
    Guid OrderId,
    PaymentMethod PaymentMethod,
    string AmountCurrency,
    string AmountAmount,
    PaymentStatus Status
);

