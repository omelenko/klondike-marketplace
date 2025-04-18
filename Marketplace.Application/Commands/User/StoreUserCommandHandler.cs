using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.User;

public class StoreUserCommandHandler : IRequestHandler<StoreUserCommand, Guid>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public StoreUserCommandHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreUserCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.User>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

