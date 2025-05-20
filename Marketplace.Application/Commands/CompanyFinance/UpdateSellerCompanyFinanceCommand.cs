﻿using MediatR;

namespace Marketplace.Application.Commands.CompanyFinance;

public record UpdateSellerCompanyFinanceCommand(
    Guid UserId,
    string BankAccount,
    string BankName,
    string BankCode,
    string TaxId,
    string PaymentDetails
) : IRequest<bool>;
