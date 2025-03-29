using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Payment;

public record GetPaymentQuery(Guid Id) : IRequest<PaymentResponse>;
