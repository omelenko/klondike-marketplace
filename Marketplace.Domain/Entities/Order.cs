using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}
public class Order : IEntity
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public User Customer { get; private set; }
    public Money TotalPrice { get; private set; }
    public OrderStatus Status { get; private set; }
    public Guid ShippingAddressId { get; private set; } // foreign key -> addresses
    public Address ShippingAddress { get; private set; }
    public Guid ShippingMethodId { get; private set; } // foreign key -> shipping methods
    public ShippingMethod ShippingMethod { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Order() { }
    public Order( 
        Guid customerId, 
        Money totalPrice,
        Guid shippingAddressId, 
        Guid shippingMethodId
        )
    {
        if (customerId == Guid.Empty)
            throw new ArgumentNullException(nameof(customerId));
        if (shippingAddressId == Guid.Empty)
            throw new ArgumentNullException(nameof(shippingAddressId));
        if (shippingMethodId == Guid.Empty)
            throw new ArgumentNullException(nameof(shippingMethodId));
        //TODO: доробити + валідація(?)
        //подумати, де зберігати «адреси доставки», це можуть бути як нова пошта, так і прямі адреси


        Id = Guid.NewGuid();
        CustomerId = customerId;
        TotalPrice = totalPrice;
        ShippingAddressId = shippingAddressId;
        ShippingMethodId = shippingMethodId;
        CreatedAt = DateTime.Now;
    }
}
