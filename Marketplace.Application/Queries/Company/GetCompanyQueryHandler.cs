using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Company;

public class GetCompanyQueryHandler : IRequestHandler<GetCompanyQuery, CompanyResponse>
{
    private readonly ICompanyRepository _repository;
    private readonly IMapper _mapper;

    public GetCompanyQueryHandler(ICompanyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CompanyResponse> Handle(GetCompanyQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<CompanyResponse>(item);
    }
}
