using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.CompanySchedule;

public class GetCompanyScheduleQueryHandler : IRequestHandler<GetCompanyScheduleQuery, CompanyScheduleResponse>
{
    private readonly ICompanyScheduleRepository _repository;
    private readonly IMapper _mapper;

    public GetCompanyScheduleQueryHandler(ICompanyScheduleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CompanyScheduleResponse> Handle(GetCompanyScheduleQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<CompanyScheduleResponse>(item);
    }
}
