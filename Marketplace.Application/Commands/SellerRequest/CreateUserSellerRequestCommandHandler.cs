﻿using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class CreateUserSellerRequestCommandHandler : IRequestHandler<CreateUserSellerRequestCommand, Guid>
{
    private readonly ISellerRequestRepository _sellerRequestRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IUserRepository _userRepository;

    public CreateUserSellerRequestCommandHandler(
        ISellerRequestRepository sellerRequestRepository,
        ICompanyRepository companyRepository,
        IUserRepository userRepository)
    {
        _sellerRequestRepository = sellerRequestRepository;
        _companyRepository = companyRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateUserSellerRequestCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує користувач
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"Користувач з ID {request.UserId} не знайдений.");

        // Перевіряємо, чи існує компанія
        var company = await _companyRepository.GetByIdAsync(request.CompanyId, cancellationToken);
        if (company == null)
            throw new InvalidOperationException($"Компанія з ID {request.CompanyId} не знайдена.");

        // Перевіряємо, чи вже існує запит від цього користувача для цієї компанії
        var existingRequests = await _sellerRequestRepository.GetAllAsync(
            filter: sr => sr.UserId == request.UserId && sr.CompanyId == request.CompanyId,
            cancellationToken: cancellationToken
        );

        if (existingRequests.Any(sr => sr.Status == RequestStatus.Pending))
            throw new InvalidOperationException("Ви вже подали запит на роль продавця для цієї компанії, який ще не розглянуто.");

        // Створюємо новий запит
        var sellerRequest = new Domain.Entities.SellerRequest(
            request.UserId,
            request.CompanyId,
            request.AdditionalInfo
        );

        await _sellerRequestRepository.AddAsync(sellerRequest, cancellationToken);
        return sellerRequest.Id;
    }
}
