using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public enum PaymentMethod
{
    Card,
    PayPal,
    BankTransfer
}
public enum PaymentStatus
{
    Pending,
    Completed,
    Failed
}
public class Payment : IEntity
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    //бібліотека мані
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Payment() {   }

    public Payment(
        Guid orderId, 
        Money amount
        )
    {
        if (orderId == Guid.Empty)
            throw new ArgumentNullException(nameof(orderId));
        //validation

        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }
}
