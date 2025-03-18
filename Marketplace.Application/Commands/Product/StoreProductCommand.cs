using MediatR;

namespace Marketplace.Application.Commands.Product;

public record StoreProductCommand(
    Guid CompanyId,
    string Name,
    string Slug,
    string Description,
    string PriceCurrency,
    string PriceAmount,
    uint Stock,
    Guid CategoryId,
    Dictionary<string, string>? Attributes,
    string MetaTitle,
    string MetaDescription,
    string MetaImage
) : IRequest<Guid>;

