namespace Marketplace.Application.Responses;

public class AddressResponse
{
    public Guid Id { get; set; }
    public string Region { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PostalCode { get; set; }

    public AddressResponse() { }

    public AddressResponse(Guid id, string region, string city, string street, string postalCode)
    {
        Id = id;
        Region = region;
        City = city;
        Street = street;
        PostalCode = postalCode;
    }
}