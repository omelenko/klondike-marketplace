using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public record PaymentResponse(
    Guid Id,
    PaymentMethod PaymentMethod,
    string AmountCurrency,
    string AmountAmount,
    PaymentStatus Status
);