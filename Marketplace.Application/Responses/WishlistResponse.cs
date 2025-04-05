namespace Marketplace.Application.Responses;

public class WishlistResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public WishlistResponse() { }
    public WishlistResponse(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}