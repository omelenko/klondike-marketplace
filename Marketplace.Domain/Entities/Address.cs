using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class Address
{
    public Guid Id { get; private set; }
    public AddressVO AddressVO { get; private set; }
    private Address() { }
    public Address(AddressVO addresVO)
    {
        AddressVO = addresVO;
    }
}
