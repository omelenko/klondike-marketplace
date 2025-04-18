using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.ShippingMethod;

public class GetShippingMethodQueryHandler : IRequestHandler<GetShippingMethodQuery, ShippingMethodResponse>
{
    private readonly IShippingMethodRepository _repository;
    private readonly IMapper _mapper;

    public GetShippingMethodQueryHandler(IShippingMethodRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ShippingMethodResponse> Handle(GetShippingMethodQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<ShippingMethodResponse>(item);
    }
}
