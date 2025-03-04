using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class Chat
{
    public Guid Id { get; private set; }
    public Guid SellerId { get; private set; } //(fk -> users) якщо чат з магазином
    public User Seller { get; private set; }
    public Guid BuyerId { get; private set; } //(fk -> users) 
    public User Buyer { get; private set; }
    public Guid? CompanyId { get; private set; } //(null, fk -> companies) якщо чат з компанією
    public Company? Company { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Chat() { }
    public Chat(
        Guid sellerId, 
        Guid buyerId, 
        Guid? companyId
        )
    {
        if (sellerId == Guid.Empty)
            throw new ArgumentNullException(nameof(sellerId));
        if (buyerId == Guid.Empty)
            throw new ArgumentNullException(nameof(buyerId));
        //if (companyId == Guid.Empty)
        //    throw new ArgumentNullException(nameof(companyId));

        //validation?

        Id = Guid.NewGuid();
        SellerId = sellerId;
        BuyerId = buyerId;
        CompanyId = companyId;
        CreatedAt = DateTime.Now;
    }
    public Chat(
        Guid sellerId,
        Guid buyerId
        )
    {

        //validation?

        Id = Guid.NewGuid();
        SellerId = sellerId;
        BuyerId = buyerId;
        CompanyId = null;
        CreatedAt = DateTime.Now;
    }
}
