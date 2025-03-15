using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;

public class Company : IEntity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Slug Slug { get; private set; }
    public string Description { get; private set; }
    public Url Image { get; private set; }
    public Email ContactEmail { get; private set; }
    public Phone ContactPhone { get; private set; }
    public AddressVO Address { get; private set; }
    public bool IsApproved { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedById { get; private set; }
    public Meta Meta { get; private set; }

    private Company() { } // Для EF Core

    public Company(
            string name,
            Slug slug,
            string description,
            Url image,
            Email contactEmail,
            Phone contactPhone,
            AddressVO address,
            Meta meta
        )
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        if (name.Length > 100)
            throw new ArgumentException("Ім'я не має перевищувати 100 символів.", nameof(name));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException(nameof(description));
        if (name.Length > 500)
            throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(description));

        Id = Guid.NewGuid();
        Name = name;
        Slug = slug ?? throw new ArgumentNullException(nameof(slug));
        Description = description;
        Image = image ?? throw new ArgumentNullException(nameof(image));
        ContactEmail = contactEmail ?? throw new ArgumentNullException(nameof(contactEmail));
        ContactPhone = contactPhone ?? throw new ArgumentNullException(nameof(contactPhone));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Meta = meta ?? throw new ArgumentNullException(nameof(meta));
        IsApproved = false;
    }

    public void Approve(Guid approvedById)
    {
        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedById = approvedById;
    }
}
