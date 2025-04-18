using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class StoreCompanyCommandHandler : IRequestHandler<StoreCompanyCommand, Guid>
{
    private readonly ICompanyRepository _repository;
    private readonly IMapper _mapper;

    public StoreCompanyCommandHandler(ICompanyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreCompanyCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Company>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

