using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Address;

public class GetAllAddressQueryHandler : IRequestHandler<GetAllAddressQuery, List<AddressResponse>>
{
    private readonly IAddressRepository _repository;
    private readonly IMapper _mapper;

    public GetAllAddressQueryHandler(IAddressRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<AddressResponse>> Handle(GetAllAddressQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<AddressResponse>>(items);
    }
}
