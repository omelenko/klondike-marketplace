namespace Marketplace.Application.Responses;

public class AddressResponse
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Region { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PostalCode { get; set; }

    public AddressResponse() { }

    public AddressResponse(Guid id, string region, string city, string street, string postalCode, Guid? userId = null)
    {
        Id = id;
        UserId = userId;
        Region = region;
        City = city;
        Street = street;
        PostalCode = postalCode;
    }
}