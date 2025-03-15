using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;
public class Address : IEntity
{
    public Guid Id { get; private set; }
    public AddressVO AddressVO { get; private set; }
    private Address() { }
    public Address(AddressVO addresVO)
    {
        AddressVO = addresVO;
    }
}
