using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class Favorite : IEntity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public AddressVO Address { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    private Favorite() { }
    public Favorite(
        Guid userId,
        AddressVO address
        )
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        //validation

        Id = Guid.NewGuid();
        UserId = userId;
        Address = address;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }
}
