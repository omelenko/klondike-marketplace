﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record UpdateSellerCompanySettingsCommand(
    Guid UserId,
    string ContactEmail,
    string ContactPhone,
    string AddressRegion,
    string AddressStreet,
    string AddressCity,
    string AddressPostalCode,
    string MetaTitle,
    string MetaDescription,
    string MetaImage
) : IRequest<bool>;
