using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class StoreProductCommandHandler : IRequestHandler<StoreProductCommand, Guid>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public StoreProductCommandHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreProductCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Product>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

