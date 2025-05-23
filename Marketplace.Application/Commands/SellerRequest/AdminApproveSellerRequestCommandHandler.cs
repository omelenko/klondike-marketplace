﻿﻿using MediatR;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Commands.SellerRequest;

public class AdminApproveSellerRequestCommandHandler : IRequestHandler<AdminApproveSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public AdminApproveSellerRequestCommandHandler(
        ISellerRequestRepository repository,
        ICompanyUserRepository companyUserRepository)
    {
        _repository = repository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(AdminApproveSellerRequestCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Отримуємо запит на роль продавця
            var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
            if (sellerRequest == null)
            {
                return false;
            }

            // Схвалюємо запит
            await _repository.ApproveAsync(request.RequestId, request.AdminId, cancellationToken);

            // Додаємо користувача до компанії як продавця
            var companyUser = new Domain.Entities.CompanyUser(
                sellerRequest.UserId,
                sellerRequest.CompanyId,
                false // Не власник
            );

            await _companyUserRepository.AddAsync(companyUser, cancellationToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
