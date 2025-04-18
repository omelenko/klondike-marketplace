using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Notification;

public class GetNotificationQueryHandler : IRequestHandler<GetNotificationQuery, NotificationResponse>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public GetNotificationQueryHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationResponse> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<NotificationResponse>(item);
    }
}
