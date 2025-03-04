using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public enum Name
{
    NovaPoshta,
    Сourier,
    SelfPickup
}

public class ShippingMethod
{
    public Guid Id { get; private set; }
    public MoneyVO Price { get; private set; }
    public uint EstimatedDays { get; private set; }
    public Name Name { get; private set; }
    public ShippingMethod() { }
    public ShippingMethod(
        MoneyVO price, 
        uint estimatedDays)
    {
        Id = Guid.NewGuid();
        Price = price;
        EstimatedDays = estimatedDays;
    }
}
