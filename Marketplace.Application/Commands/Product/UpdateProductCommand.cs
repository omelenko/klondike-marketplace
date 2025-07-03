using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public record UpdateProductCommand(
    Guid Id,
    string? Name,
    string? Slug,
    string? Description,
    Currency? PriceCurrency,
    decimal? PriceAmount,
    uint? Stock,
    uint? Sales,
    Guid? CategoryId,
    Dictionary<string, string>? Attributes,
    ProductStatus? Status,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId,
    string? MetaTitle,
    string? MetaDescription,
    string? MetaImage
) : IRequest<bool>
{
    public Guid? SellerId { get; init; }
};