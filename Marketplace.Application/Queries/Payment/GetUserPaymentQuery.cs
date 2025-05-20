﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Payment;

public record GetUserPaymentQuery(Guid PaymentId, Guid UserId) : IRequest<PaymentResponse>;
