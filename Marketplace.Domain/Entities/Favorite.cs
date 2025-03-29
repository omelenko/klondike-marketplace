using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;
public class Favorite : IEntity
{
    private AddressVO _address;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public AddressVO Address
    {
        get => _address;
        set => UpdateAddress(value);
    }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Favorite() { }

    public Favorite(
        Guid userId,
        AddressVO address)
    {
        Validate(userId, address);

        Id = Guid.NewGuid();
        UserId = userId;
        Address = address;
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
                region ?? Address.Region,
                city ?? Address.City,
                street ?? Address.Street,
                postalCode ?? Address.PostalCode));
        }
        UpdatedAt = DateTime.UtcNow;
    }
    public void UpdateAddress(AddressVO newAddress)
    {
        _address = newAddress;
        UpdatedAt = DateTime.UtcNow;
    }

    private void Validate(Guid userId, AddressVO address)
    {
        if (userId == Guid.Empty) throw new ArgumentNullException(nameof(userId), "Ідентифікатор користувача не може бути порожнім.");
        if (address == null) throw new ArgumentNullException(nameof(address), "Адреса не може бути пустою.");
    }
}