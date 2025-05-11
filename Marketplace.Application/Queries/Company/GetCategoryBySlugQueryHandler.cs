using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Company;

public class GetCompanyBySlugQueryHandler : IRequestHandler<GetCompanyBySlugQuery, CompanyResponse>
{
    private readonly ICompanyRepository _repository;
    private readonly IMapper _mapper;

    public GetCompanyBySlugQueryHandler(ICompanyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CompanyResponse> Handle(GetCompanyBySlugQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetBySlugAsync(request.Slug, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<CompanyResponse>(item);
    }
}
