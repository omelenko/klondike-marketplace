using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public record StorePaymentCommand(
    Guid OrderId,
    PaymentMethod PaymentMethod,
    Currency AmountCurrency,
    decimal AmountAmount,
    PaymentStatus Status
) : IRequest<Guid>;

