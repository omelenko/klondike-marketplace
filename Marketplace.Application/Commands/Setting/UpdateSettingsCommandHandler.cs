using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using SettingTypeEnum = Marketplace.Domain.Enums.SettingType;

namespace Marketplace.Application.Commands.Setting;

public class UpdateSettingsCommandHandler : IRequestHandler<UpdateSettingsCommand, bool>
{
    private readonly ISettingRepository _settingRepository;

    public UpdateSettingsCommandHandler(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    public async Task<bool> Handle(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        try
        {
            foreach (var setting in request.Settings)
            {
                var settingType = DetermineSettingType(setting.Key, setting.Value);
                await _settingRepository.UpsertAsync(
                    setting.Key,
                    setting.Value,
                    request.Category,
                    (SettingType)settingType,
                    cancellationToken: cancellationToken);
            }

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private SettingTypeEnum DetermineSettingType(string key, string value)
    {
        // Determine type based on key patterns and value format
        if (key.Contains("enable") || key.Contains("enabled") || key.Contains("maintenance"))
        {
            return SettingTypeEnum.Boolean;
        }

        if (key.Contains("port") || key.Contains("limit") || key.Contains("per_page"))
        {
            return SettingTypeEnum.Integer;
        }

        if (key.Contains("amount") || key.Contains("rate") || key.Contains("commission"))
        {
            return SettingTypeEnum.Decimal;
        }

        if (bool.TryParse(value, out _))
        {
            return SettingTypeEnum.Boolean;
        }

        if (int.TryParse(value, out _))
        {
            return SettingTypeEnum.Integer;
        }

        if (decimal.TryParse(value, out _))
        {
            return SettingTypeEnum.Decimal;
        }

        return SettingTypeEnum.String;
    }
}
