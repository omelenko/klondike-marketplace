using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class StoreCompanyUserCommandHandler : IRequestHandler<StoreCompanyUserCommand, Guid>
{
    private readonly ICompanyUserRepository _repository;
    private readonly IMapper _mapper;

    public StoreCompanyUserCommandHandler(ICompanyUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreCompanyUserCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.CompanyUser>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.UserId;
    }
}

