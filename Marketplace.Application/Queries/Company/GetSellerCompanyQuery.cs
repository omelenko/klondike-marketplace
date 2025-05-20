﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Company;

public record GetSellerCompanyQuery(Guid UserId) : IRequest<CompanyResponse>;
