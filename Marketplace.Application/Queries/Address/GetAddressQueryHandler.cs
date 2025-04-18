using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Address;

public class GetAddressQueryHandler : IRequestHandler<GetAddressQuery, AddressResponse>
{
    private readonly IAddressRepository _repository;
    private readonly IMapper _mapper;

    public GetAddressQueryHandler(IAddressRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AddressResponse> Handle(GetAddressQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<AddressResponse>(item);
    }
}
