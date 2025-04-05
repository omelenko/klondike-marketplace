namespace Marketplace.Application.Responses;

public class ChatResponse
{
    public Guid Id { get; set; }
    public Guid SellerId { get; set; }
    public Guid BuyerId { get; set; }
    public Guid CompanyId { get; set; }

    public ChatResponse() { }
    public ChatResponse(Guid id, Guid sellerId, Guid buyerId, Guid companyId)
    {
        Id = id;
        SellerId = sellerId;
        BuyerId = buyerId;
        CompanyId = companyId;
    }
}
