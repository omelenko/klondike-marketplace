﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.CompanyFinance;

public record GetSellerCompanyFinanceQuery(Guid UserId) : IRequest<CompanyFinanceResponse>;
