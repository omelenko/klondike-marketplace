using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Review;

public record GetAllReviewQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    double? MinRating = null,
    double? MaxRating = null,
    Guid? ProductId = null,
    string? ProductSlug = null,
    Guid? UserId = null,
    string? UserEmail = null
    ) : PaginatedQuery<ReviewResponse>(Filter, OrderBy, Descending, Page, PageSize);
