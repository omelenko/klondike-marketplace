using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Setting;

public class GetPublicSettingsQueryHandler : IRequestHandler<GetPublicSettingsQuery, Dictionary<string, object>>
{
    private readonly ISettingRepository _settingRepository;

    public GetPublicSettingsQueryHandler(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    public async Task<Dictionary<string, object>> Handle(GetPublicSettingsQuery request, CancellationToken cancellationToken)
    {
        var publicSettings = await _settingRepository.GetPublicSettingsAsync(cancellationToken);
        
        var result = new Dictionary<string, object>();
        
        foreach (var setting in publicSettings)
        {
            // Групуємо налаштування за категоріями
            if (!result.ContainsKey(setting.Category))
            {
                result[setting.Category] = new Dictionary<string, string>();
            }
            
            var categorySettings = (Dictionary<string, string>)result[setting.Category];
            categorySettings[setting.Key] = setting.Value;
        }

        return result;
    }
}
