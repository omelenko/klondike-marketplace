using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Notification;

public class GetAllNotificationQueryHandler : IRequestHandler<GetAllNotificationQuery, List<NotificationResponse>>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public GetAllNotificationQueryHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<NotificationResponse>> Handle(GetAllNotificationQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<NotificationResponse>>(items);
    }
}
