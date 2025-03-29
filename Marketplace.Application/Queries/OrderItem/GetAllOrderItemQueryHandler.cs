using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.OrderItem;

public class GetAllOrderItemQueryHandler : IRequestHandler<GetAllOrderItemQuery, List<OrderItemResponse>>
{
    private readonly IOrderItemRepository _repository;
    private readonly IMapper _mapper;

    public GetAllOrderItemQueryHandler(IOrderItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<OrderItemResponse>> Handle(GetAllOrderItemQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<OrderItemResponse>>(items);
    }
}
