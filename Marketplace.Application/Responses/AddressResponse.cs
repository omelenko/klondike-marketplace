namespace Marketplace.Application.Responses;

public class AddressResponse
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public string Region { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PostalCode { get; set; }
    public string FullAddress { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Статистика використання
    public int OrdersCount { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public bool IsActive { get; set; }

    public AddressResponse() { }

    public AddressResponse(Guid id, string region, string city, string street, string postalCode,
        Guid? userId = null, string userName = null, string userEmail = null,
        DateTime createdAt = default, DateTime? updatedAt = null,
        int ordersCount = 0, DateTime? lastUsedAt = null, bool isActive = true)
    {
        Id = id;
        UserId = userId;
        UserName = userName ?? "Unknown";
        UserEmail = userEmail ?? "Unknown";
        Region = region;
        City = city;
        Street = street;
        PostalCode = postalCode;
        FullAddress = $"{street}, {city}, {region}, {postalCode}";
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        OrdersCount = ordersCount;
        LastUsedAt = lastUsedAt;
        IsActive = isActive;
    }
}