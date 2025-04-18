using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Notification;

public class StoreNotificationCommandHandler : IRequestHandler<StoreNotificationCommand, Guid>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public StoreNotificationCommandHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreNotificationCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Notification>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

