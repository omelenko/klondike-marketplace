using MediatR;

namespace Marketplace.Application.Commands.Setting;

public record UpdateSettingsCommand(
    string Category,
    Dictionary<string, string> Settings
) : IRequest<bool>;
