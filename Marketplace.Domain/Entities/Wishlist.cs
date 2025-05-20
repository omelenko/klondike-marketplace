namespace Marketplace.Domain.Entities;
public class Wishlist : IEntity
{
    private string _name;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string Name
    {
        get => _name;
        set => UpdateName(value);
    }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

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
        CreatedAt = DateTime.UtcNow;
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
        _name = name;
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
