using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetProductFiltersQuery(string categorySlug, string status) : IRequest<Dictionary<string, Dictionary<string, int>>>;
// This query is used to retrieve the filters for products.
// It returns a dictionary where the key is the attribute name and the value is a dictionary of attribute values with their counts.
// Example: { "Бренд": {"Apple": 5, "Samsung": 3}, "Колір": {"Чорний": 8, "Білий": 4} }
