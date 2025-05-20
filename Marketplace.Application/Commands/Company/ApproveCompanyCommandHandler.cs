﻿﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class ApproveCompanyCommandHandler : IRequestHandler<ApproveCompanyCommand, bool>
{
    private readonly ICompanyRepository _repository;

    public ApproveCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ApproveCompanyCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var company = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (company == null)
                return false;

            // Використовуємо системний ID для схвалення, оскільки ми не маємо доступу до ID користувача в обробнику команд
            // В контролері ми передамо ID поточного користувача
            await _repository.ApproveAsync(request.Id, Guid.Empty, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
