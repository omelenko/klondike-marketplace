namespace Marketplace.Application.Responses;

public class ProductWithImagesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public decimal PriceAmount { get; set; }
    public string PriceCurrency { get; set; }
    public uint Stock { get; set; }
    public uint Sales { get; set; }
    public string Status { get; set; }
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public Dictionary<string, string>? Attributes { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Meta information
    public string MetaTitle { get; set; }
    public string MetaDescription { get; set; }
    public string? MetaImage { get; set; }
    
    // Images
    public List<ProductImageResponse> Images { get; set; } = new();
    public ProductImageResponse? MainImage => Images.FirstOrDefault(i => i.IsMain);
}


