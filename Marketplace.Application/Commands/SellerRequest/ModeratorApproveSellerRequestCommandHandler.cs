﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class ModeratorApproveSellerRequestCommandHandler : IRequestHandler<ModeratorApproveSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public ModeratorApproveSellerRequestCommandHandler(
        ISellerRequestRepository repository,
        ICompanyUserRepository companyUserRepository)
    {
        _repository = repository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(ModeratorApproveSellerRequestCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
            if (sellerRequest == null)
                return false;

            // Схвалюємо запит
            await _repository.ApproveAsync(request.RequestId, request.ModeratorId, cancellationToken);

            // Додаємо користувача до компанії як продавця
            var companyUser = new Domain.Entities.CompanyUser(
                sellerRequest.UserId,
                sellerRequest.CompanyId,
                false // Не власник
            );

            await _companyUserRepository.AddAsync(companyUser, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
