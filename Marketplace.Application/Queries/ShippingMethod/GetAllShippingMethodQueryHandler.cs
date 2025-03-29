using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.ShippingMethod;

public class GetAllShippingMethodQueryHandler : IRequestHandler<GetAllShippingMethodQuery, List<ShippingMethodResponse>>
{
    private readonly IShippingMethodRepository _repository;
    private readonly IMapper _mapper;

    public GetAllShippingMethodQueryHandler(IShippingMethodRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ShippingMethodResponse>> Handle(GetAllShippingMethodQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<ShippingMethodResponse>>(items);
    }
}
