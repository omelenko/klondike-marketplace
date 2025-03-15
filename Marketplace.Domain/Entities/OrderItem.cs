using Marketplace.Domain.Exceptions;
using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class OrderItem : IEntity
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; }
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }
    //кількість від 1
    public uint Quantity { get; private set; }
    public Money Price { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private OrderItem() { }

    public OrderItem(
        Guid orderId,
        Guid productId, 
        uint quantity, 
        Money price
        )
    {
        if (orderId == Guid.Empty)
            throw new ArgumentNullException(nameof(orderId));
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId));
        //if (quantity <= 0)
        //    throw new DomainException("Кількість повинна бути більшою за 0.");
        //TODO: доробити + валідація

        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }
}
