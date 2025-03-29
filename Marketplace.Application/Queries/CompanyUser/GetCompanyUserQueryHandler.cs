using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.CompanyUser;

public class GetCompanyUserQueryHandler : IRequestHandler<GetCompanyUserQuery, CompanyUserResponse>
{
    private readonly ICompanyUserRepository _repository;
    private readonly IMapper _mapper;

    public GetCompanyUserQueryHandler(ICompanyUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CompanyUserResponse> Handle(GetCompanyUserQuery request, CancellationToken cancellationToken)
    {
        //var item = await _repository.GetByIdAsync(request.Id);
        //if (item == null)
        //    return null;

        //return _mapper.Map<CompanyUserResponse>(item);
        return null;
    }
}
