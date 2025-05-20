﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Company;

public class GetSellerCompanyQueryHandler : IRequestHandler<GetSellerCompanyQuery, CompanyResponse>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IMapper _mapper;

    public GetSellerCompanyQueryHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository,
        IMapper mapper)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
        _mapper = mapper;
    }

    public async Task<CompanyResponse> Handle(GetSellerCompanyQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return null;

        // Отримуємо компанію
        var company = await _companyRepository.GetByIdAsync(
            companyUser.CompanyId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.Company, object>>[] {
                c => c.ApprovedByUser
            });
        
        if (company == null)
            return null;

        return _mapper.Map<CompanyResponse>(company);
    }
}
