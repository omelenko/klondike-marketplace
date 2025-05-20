﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Company;

public record GetSellerCompanySettingsQuery(Guid UserId) : IRequest<CompanySettingsResponse>;
