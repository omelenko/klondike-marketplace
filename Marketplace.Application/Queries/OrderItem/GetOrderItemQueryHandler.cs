using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.OrderItem;

public class GetOrderItemQueryHandler : IRequestHandler<GetOrderItemQuery, OrderItemResponse>
{
    private readonly IOrderItemRepository _repository;
    private readonly IMapper _mapper;

    public GetOrderItemQueryHandler(IOrderItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<OrderItemResponse> Handle(GetOrderItemQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<OrderItemResponse>(item);
    }
}
