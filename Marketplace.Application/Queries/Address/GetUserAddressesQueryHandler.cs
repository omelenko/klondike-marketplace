using MediatR;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Queries.Address;

public class GetUserAddressesQueryHandler : IRequestHandler<GetUserAddressesQuery, IEnumerable<AddressResponse>>
{
    private readonly IAddressRepository _addressRepository;

    public GetUserAddressesQueryHandler(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task<IEnumerable<AddressResponse>> Handle(GetUserAddressesQuery request, CancellationToken cancellationToken)
    {
        var addresses = await _addressRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        return addresses.Select(address => new AddressResponse(
            address.Id,
            address.AddressVO.Region,
            address.AddressVO.City,
            address.AddressVO.Street,
            address.AddressVO.PostalCode,
            address.UserId
        ));
    }
}
