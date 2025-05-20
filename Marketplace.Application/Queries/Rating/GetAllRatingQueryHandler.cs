using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Rating;

public class GetAllRatingQueryHandler :
    PaginatedQueryHandler<GetAllRatingQuery, Domain.Entities.Rating, RatingResponse>,
    IRequestHandler<GetAllRatingQuery, PaginatedResponse<RatingResponse>>
{
    private readonly IRatingRepository _repository;

    public GetAllRatingQueryHandler(
        IRatingRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<RatingResponse>> Handle(GetAllRatingQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Rating, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Product.Slug.Value.Contains(request.Filter) ||
                    a.Product.Name.Contains(request.Filter) ||
                    a.Product.Status.ToString().Contains(request.Filter) ||
                    //a.Attributes
                    a.Product.Description.Contains(request.Filter) ||
                    a.Product.Company.Name.Contains(request.Filter) ||
                    a.Product.Company.Slug.Value.Contains(request.Filter) ||
                    a.Product.Company.Address.City.Contains(request.Filter) ||
                    a.Product.Company.Address.Region.Contains(request.Filter) ||
                    a.Product.Company.Address.Street.Contains(request.Filter) ||
                    a.Product.Company.Address.PostalCode.Contains(request.Filter) ||
                    a.Product.Company.ContactEmail.Value.Contains(request.Filter) ||
                    a.Product.Company.ContactPhone.Value.Contains(request.Filter) ||
                    a.Product.Company.Description.Contains(request.Filter) ||
                    a.Product.Category.Name.Contains(request.Filter) ||
                    a.Product.Category.Slug.Value.Contains(request.Filter) ||
                    a.Accuracy.ToString().Contains(request.Filter) ||
                    a.DeliveryTime.ToString().Contains(request.Filter) ||
                    a.Service.ToString().Contains(request.Filter) ||
                    a.Comment!.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Rating, object>>[] {
                r => r.Product,
                r => r.Product.Company,
                r => r.Product.Category,
                r => r.User
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "ratings");
    }
}
