using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Company;

public class GetDetailedCompanyQueryHandler : IRequestHandler<GetDetailedCompanyQuery, DetailedCompanyResponse>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyFinanceRepository _companyFinanceRepository;
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly IMapper _mapper;

    public GetDetailedCompanyQueryHandler(
        ICompanyRepository companyRepository,
        ICompanyFinanceRepository companyFinanceRepository,
        ICompanyScheduleRepository companyScheduleRepository,
        IMapper mapper)
    {
        _companyRepository = companyRepository;
        _companyFinanceRepository = companyFinanceRepository;
        _companyScheduleRepository = companyScheduleRepository;
        _mapper = mapper;
    }

    public async Task<DetailedCompanyResponse> Handle(GetDetailedCompanyQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо основну інформацію про компанію
        var company = await _companyRepository.GetByIdAsync(request.Id, cancellationToken);
        if (company == null)
            return null;

        var response = _mapper.Map<DetailedCompanyResponse>(company);

        // Отримуємо фінансову інформацію
        var finance = await _companyFinanceRepository.GetByCompanyIdAsync(request.Id, cancellationToken);
        if (finance != null)
        {
            response.Finance = _mapper.Map<CompanyFinanceResponse>(finance);
        }

        // Отримуємо розклад
        var schedules = await _companyScheduleRepository.GetAllAsync(
            filter: cs => cs.CompanyId == request.Id,
            orderBy: "Day",
            cancellationToken: cancellationToken);

        response.Schedule = _mapper.Map<List<CompanyScheduleResponse>>(schedules);

        return response;
    }
}
