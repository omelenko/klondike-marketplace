namespace Marketplace.Application.Responses;

public class FavoriteResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Region { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PostalCode { get; set; }
    public FavoriteResponse() { }
    public FavoriteResponse(Guid id, Guid userId, string region, string city, string street, string postalCode)
    {
        Id = id;
        UserId = userId;
        Region = region;
        City = city;
        Street = street;
        PostalCode = postalCode;
    }
}