using MediatR;

namespace Marketplace.Application.Queries.Setting;

public record GetPublicSettingsByCategoryQuery(
    string Category
) : IRequest<Dictionary<string, string>>;
