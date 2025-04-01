using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Payment;

public record GetAllPaymentQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : IRequest<PaginatedResponse<PaymentResponse>>;
