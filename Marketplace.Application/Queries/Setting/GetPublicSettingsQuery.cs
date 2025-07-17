using MediatR;

namespace Marketplace.Application.Queries.Setting;

public record GetPublicSettingsQuery() : IRequest<Dictionary<string, object>>;
