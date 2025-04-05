namespace Marketplace.Application.Responses;

public class ProductImageResponse
{
    public Guid Id { get; set; }
    public string Image { get; set; }
    public ProductImageResponse() { }
    public ProductImageResponse(Guid id, string image)
    {
        Id = id;
        Image = image;
    }
}