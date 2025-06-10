namespace Marketplace.Application.Responses;

public class ChatResponse
{
    public Guid Id { get; set; }
    public Guid SellerId { get; set; }
    public string SellerName { get; set; }
    public Guid BuyerId { get; set; }
    public string BuyerName { get; set; }
    public Guid? CompanyId { get; set; }
    public string CompanyName { get; set; }
    public DateTime CreatedAt { get; set; }
    public int MessageCount { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public string LastMessageText { get; set; }

    public ChatResponse() { }

    public ChatResponse(Guid id, Guid sellerId, string sellerName, Guid buyerId, string buyerName,
        Guid? companyId, string companyName, DateTime createdAt, int messageCount = 0,
        DateTime? lastMessageAt = null, string lastMessageText = null)
    {
        Id = id;
        SellerId = sellerId;
        SellerName = sellerName ?? "Unknown";
        BuyerId = buyerId;
        BuyerName = buyerName ?? "Unknown";
        CompanyId = companyId;
        CompanyName = companyName ?? "No Company";
        CreatedAt = createdAt;
        MessageCount = messageCount;
        LastMessageAt = lastMessageAt;
        LastMessageText = lastMessageText ?? "No messages";
    }
}
