using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Setting;

public class GetPublicSettingsByCategoryQueryHandler : IRequestHandler<GetPublicSettingsByCategoryQuery, Dictionary<string, string>>
{
    private readonly ISettingRepository _settingRepository;

    public GetPublicSettingsByCategoryQueryHandler(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    public async Task<Dictionary<string, string>> Handle(GetPublicSettingsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var publicSettings = await _settingRepository.GetPublicSettingsAsync(cancellationToken);
        
        return publicSettings
            .Where(s => s.Category.Equals(request.Category, StringComparison.OrdinalIgnoreCase))
            .ToDictionary(s => s.Key, s => s.Value);
    }
}
