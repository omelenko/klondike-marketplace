using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetProductFiltersQuery(Guid categoryId) : IRequest<Dictionary<string, List<string>>>;
// This query is used to retrieve the filters for products.
// It returns a dictionary where the key is the filter name and the value is a list of filter values.
// Example: { "Category": ["Electronics", "Books"], "Brand": ["Apple", "Samsung"] }
