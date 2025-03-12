using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Requests;

public record StorePaymentRequest(
    Guid OrderId,
    PaymentMethod PaymentMethod,
    string AmountCurrency,
    string AmountAmount,
    PaymentStatus Status
);

public record UpdatePaymentRequest(
    PaymentMethod? PaymentMethod,
    string? AmountCurrency,
    string? AmountAmount,
    PaymentStatus? Status
);

