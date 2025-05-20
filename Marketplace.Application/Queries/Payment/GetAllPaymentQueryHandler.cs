using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Payment;

public class GetAllPaymentQueryHandler :
    PaginatedQueryHandler<GetAllPaymentQuery, Domain.Entities.Payment, PaymentResponse>,
    IRequestHandler<GetAllPaymentQuery, PaginatedResponse<PaymentResponse>>
{
    private readonly IPaymentRepository _repository;

    public GetAllPaymentQueryHandler(
        IPaymentRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<PaymentResponse>> Handle(GetAllPaymentQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Payment, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Order.Status.ToString().Contains(request.Filter) ||
                    a.Order.TotalPrice.Amount.ToString().Contains(request.Filter) ||
                    a.Status.ToString().Contains(request.Filter) ||
                    a.Amount.Amount.ToString().Contains(request.Filter) ||
                    a.PaymentMethod.ToString().Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: p => p.Order
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "payments");
    }
}
