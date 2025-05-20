﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanySchedule;

public class GetSellerCompanyScheduleQueryHandler : IRequestHandler<GetSellerCompanyScheduleQuery, List<CompanyScheduleResponse>>
{
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IMapper _mapper;

    public GetSellerCompanyScheduleQueryHandler(
        ICompanyScheduleRepository companyScheduleRepository,
        ICompanyUserRepository companyUserRepository,
        IMapper mapper)
    {
        _companyScheduleRepository = companyScheduleRepository;
        _companyUserRepository = companyUserRepository;
        _mapper = mapper;
    }

    public async Task<List<CompanyScheduleResponse>> Handle(GetSellerCompanyScheduleQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return null;

        // Отримуємо розклад компанії
        var schedules = await _companyScheduleRepository.GetAllAsync(
            filter: cs => cs.CompanyId == companyUser.CompanyId,
            orderBy: "Day",
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.CompanySchedule, object>>[] {
                cs => cs.Company
            }
        );

        return _mapper.Map<List<CompanyScheduleResponse>>(schedules);
    }
}
