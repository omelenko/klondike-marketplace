namespace Marketplace.Domain.Entities;
public class Wishlist : IEntity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Wishlist() { }
    public Wishlist(
        Guid userId,
        string name
        )
    {
        ValidateCreation(userId, name);

        Id = Guid.NewGuid();
        UserId = userId;
        Name = name;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }

    public void Update(
        string? name = null)
    {
        if (name != null) UpdateName(name);
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        if (name.Length > 100)
            throw new ArgumentException("Ім'я не має перевищувати 100 символів.", nameof(name));
        Name = name;
    }

    private void ValidateCreation(Guid userId, string name)
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        if (name.Length > 100)
            throw new ArgumentException("Ім'я не має перевищувати 100 символів.", nameof(name));
    }
}
