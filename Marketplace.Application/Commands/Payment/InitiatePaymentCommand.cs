﻿using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public record InitiatePaymentCommand(
    Guid OrderId,
    Guid UserId,
    PaymentMethod PaymentMethod,
    Currency AmountCurrency,
    decimal AmountAmount
) : IRequest<Guid>;
