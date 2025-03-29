using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.CompanySchedule;

public class GetAllCompanyScheduleQueryHandler : IRequestHandler<GetAllCompanyScheduleQuery, List<CompanyScheduleResponse>>
{
    private readonly ICompanyScheduleRepository _repository;
    private readonly IMapper _mapper;

    public GetAllCompanyScheduleQueryHandler(ICompanyScheduleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CompanyScheduleResponse>> Handle(GetAllCompanyScheduleQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<CompanyScheduleResponse>>(items);
    }
}
