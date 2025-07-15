using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Rating;

public record GetAllRatingQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    double? MinRating = null,
    double? MaxRating = null,
    int? MinService = null,
    int? MaxService = null,
    int? MinDeliveryTime = null,
    int? MaxDeliveryTime = null,
    int? MinAccuracy = null,
    int? MaxAccuracy = null,
    Guid? ProductId = null,
    string? ProductSlug = null,
    Guid? UserId = null,
    string? UserEmail = null
    ) : PaginatedQuery<RatingResponse>(Filter, OrderBy, Descending, Page, PageSize);
