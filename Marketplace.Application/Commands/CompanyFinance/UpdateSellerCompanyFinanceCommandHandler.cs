﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyFinance;

public class UpdateSellerCompanyFinanceCommandHandler : IRequestHandler<UpdateSellerCompanyFinanceCommand, bool>
{
    private readonly ICompanyFinanceRepository _companyFinanceRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public UpdateSellerCompanyFinanceCommandHandler(
        ICompanyFinanceRepository companyFinanceRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyFinanceRepository = companyFinanceRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(UpdateSellerCompanyFinanceCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId && cu.IsOwner,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return false;

        // Отримуємо фінансові налаштування компанії
        var companyFinance = await _companyFinanceRepository.GetByCompanyIdAsync(companyUser.CompanyId, cancellationToken);
        
        // Якщо фінансові налаштування не існують, створюємо нові
        if (companyFinance == null)
        {
            companyFinance = new Domain.Entities.CompanyFinance(
                companyUser.CompanyId,
                request.BankAccount,
                request.BankName,
                request.BankCode,
                request.TaxId,
                request.PaymentDetails
            );

            await _companyFinanceRepository.AddAsync(companyFinance, cancellationToken);
        }
        else
        {
            // Оновлюємо існуючі фінансові налаштування
            companyFinance.Update(
                request.BankAccount,
                request.BankName,
                request.BankCode,
                request.TaxId,
                request.PaymentDetails
            );

            await _companyFinanceRepository.UpdateAsync(companyFinance, cancellationToken);
        }

        return true;
    }
}
