namespace Marketplace.Domain.Entities;
public class Chat : IEntity
{
    public Guid Id { get; set; }
    public Guid SellerId { get; set; } //(fk -> users) якщо чат з магазином
    public User Seller { get; set; }
    public Guid BuyerId { get; set; } //(fk -> users) 
    public User Buyer { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public Chat? Company;
    public DateTime CreatedAt { get; set; }
    private Chat() { }
    public Chat(
        Guid sellerId,
        Guid buyerId
        )
    {
        ValidateCreation(sellerId, buyerId);

        Id = Guid.NewGuid();
        SellerId = sellerId;
        BuyerId = buyerId;
        CreatedAt = DateTime.Now;
    }
    //public void Update(
    //    Guid? sellerId = null,
    //    Guid? buyerId = null)
    //{
    //    if (sellerId != null) UpdateSellerId((Guid)sellerId);
    //    if (buyerId != null) UpdateBuyerId((Guid)buyerId);
    //}

    //public void UpdateSellerId(Guid sellerId)
    //{
    //    if (sellerId == Guid.Empty) throw new ArgumentNullException(nameof(sellerId));
    //    SellerId = sellerId;
    //}

    //public void UpdateBuyerId(Guid buyerId)
    //{
    //    if (buyerId == Guid.Empty) throw new ArgumentNullException(nameof(buyerId));
    //    BuyerId = buyerId;
    //}

    public void ValidateCreation(Guid sellerId, Guid buyerId)
    {
        if (sellerId == Guid.Empty) throw new ArgumentNullException(nameof(sellerId));
        if (buyerId == Guid.Empty) throw new ArgumentNullException(nameof(buyerId));
    }
}
