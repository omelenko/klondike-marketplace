﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.CompanyFinance;

public class GetSellerCompanyFinanceQueryHandler : IRequestHandler<GetSellerCompanyFinanceQuery, CompanyFinanceResponse>
{
    private readonly ICompanyFinanceRepository _companyFinanceRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IMapper _mapper;

    public GetSellerCompanyFinanceQueryHandler(
        ICompanyFinanceRepository companyFinanceRepository,
        ICompanyUserRepository companyUserRepository,
        IMapper mapper)
    {
        _companyFinanceRepository = companyFinanceRepository;
        _companyUserRepository = companyUserRepository;
        _mapper = mapper;
    }

    public async Task<CompanyFinanceResponse> Handle(GetSellerCompanyFinanceQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId && cu.IsOwner,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return null;

        // Отримуємо фінансові налаштування компанії
        var companyFinance = await _companyFinanceRepository.GetByCompanyIdAsync(companyUser.CompanyId, cancellationToken);
        if (companyFinance == null)
            return null;

        return _mapper.Map<CompanyFinanceResponse>(companyFinance);
    }
}
