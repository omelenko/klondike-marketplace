using Marketplace.Domain.ValueObjects;
namespace Marketplace.Domain.Entities;
public class Address : IEntity
{
    private AddressVO _addressVO;
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public AddressVO AddressVO
    {
        get => _addressVO;
        set => UpdateAddress(value);
    }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Address() { }
    public Address(AddressVO addresVO, Guid? userId = null)
    {
        Id = Guid.NewGuid();
        AddressVO = addresVO;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(
        string? region = null,
        string? city = null,
        string? street = null,
        string? postalCode = null)
    {
        if (region != null || city != null || street != null || postalCode != null)
        {
            UpdateAddress(new AddressVO(
                region ?? AddressVO.Region,
                city ?? AddressVO.City,
                street ?? AddressVO.Street,
                postalCode ?? AddressVO.PostalCode));
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void UpdateAddress(AddressVO address)
    {
        _addressVO = address;
        UpdatedAt = DateTime.UtcNow;
    }
}
