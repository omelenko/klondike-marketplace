using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;

public record StorePaymentRequest(
    Guid OrderId,
    PaymentMethod PaymentMethod,
    string AmountCurrency,
    string AmountAmount,
    PaymentStatus Status
);

public record UpdatePaymentRequest(
    Guid Id,
    PaymentMethod? PaymentMethod,
    string? AmountCurrency,
    string? AmountAmount,
    PaymentStatus? Status
);

