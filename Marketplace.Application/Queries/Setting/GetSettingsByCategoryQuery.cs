using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Setting;

public record GetSettingsByCategoryQuery(
    string Category
) : IRequest<Dictionary<string, string>>;
