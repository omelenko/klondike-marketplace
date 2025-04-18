using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class StoreMessageCommandHandler : IRequestHandler<StoreMessageCommand, Guid>
{
    private readonly IMessageRepository _repository;
    private readonly IMapper _mapper;

    public StoreMessageCommandHandler(IMessageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreMessageCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Message>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

