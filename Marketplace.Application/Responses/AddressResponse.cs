namespace Marketplace.Application.Responses;

public class AddressResponse
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string UserName { get; set; }
    public string Region { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PostalCode { get; set; }
    public string FullAddress { get; set; }

    public AddressResponse() { }

    public AddressResponse(Guid id, string region, string city, string street, string postalCode, Guid? userId = null, string userName = null)
    {
        Id = id;
        UserId = userId;
        UserName = userName ?? "Unknown";
        Region = region;
        City = city;
        Street = street;
        PostalCode = postalCode;
        FullAddress = $"{street}, {city}, {region}, {postalCode}";
    }
}