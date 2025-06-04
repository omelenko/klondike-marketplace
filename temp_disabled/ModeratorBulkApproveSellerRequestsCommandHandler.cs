﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class ModeratorBulkApproveSellerRequestsCommandHandler : IRequestHandler<ModeratorBulkApproveSellerRequestsCommand, int>
{
    private readonly ISellerRequestRepository _repository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public ModeratorBulkApproveSellerRequestsCommandHandler(
        ISellerRequestRepository repository,
        ICompanyUserRepository companyUserRepository)
    {
        _repository = repository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<int> Handle(ModeratorBulkApproveSellerRequestsCommand request, CancellationToken cancellationToken)
    {
        int approvedCount = 0;

        try
        {
            // Отримуємо всі запити
            var sellerRequests = await _repository.GetAllAsync(
                filter: sr => request.RequestIds.Contains(sr.Id),
                cancellationToken: cancellationToken
            );

            // Схвалюємо кожен запит
            foreach (var sellerRequest in sellerRequests)
            {
                try
                {
                    // Схвалюємо запит
                    await _repository.ApproveAsync(sellerRequest.Id, request.ModeratorId, cancellationToken);

                    // Додаємо користувача до компанії як продавця
                    var companyUser = new Domain.Entities.CompanyUser(
                        sellerRequest.UserId,
                        sellerRequest.CompanyId,
                        false // Не власник
                    );

                    await _companyUserRepository.AddAsync(companyUser, cancellationToken);
                    approvedCount++;
                }
                catch
                {
                    // Ігноруємо помилки для окремих запитів
                }
            }
        }
        catch
        {
            // Якщо виникла помилка, повертаємо кількість успішно схвалених запитів
        }

        return approvedCount;
    }
}
