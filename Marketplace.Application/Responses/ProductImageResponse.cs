namespace Marketplace.Application.Responses;

public class ProductImageResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string Image { get; set; }
    public ProductImageResponse() { }
    public ProductImageResponse(Guid id, Guid productId, string image)
    {
        Id = id;
        ProductId = productId;
        Image = image;
    }
}