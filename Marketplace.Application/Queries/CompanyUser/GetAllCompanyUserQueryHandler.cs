using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.CompanyUser;

public class GetAllCompanyUserQueryHandler : IRequestHandler<GetAllCompanyUserQuery, List<CompanyUserResponse>>
{
    private readonly ICompanyUserRepository _repository;
    private readonly IMapper _mapper;

    public GetAllCompanyUserQueryHandler(ICompanyUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CompanyUserResponse>> Handle(GetAllCompanyUserQuery request, CancellationToken cancellationToken)
    {
        //var items = await _repository.GetAllAsync();
        //return _mapper.Map<List<CompanyUserResponse>>(items);
        return null;
    }
}
