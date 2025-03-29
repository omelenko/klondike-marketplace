namespace Marketplace.Domain.Entities;

public class Notification : IEntity
{
    private string _title;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string Title
    {
        get => _title;
        set => UpdateTitle(value);
    }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    private Notification() { } // Для EF Core

    public Notification(
        Guid userId,
        string title
    )
    {
        ValidateCreation(userId, title);

        Id = Guid.NewGuid();
        UserId = userId;
        Title = title;
        IsRead = false;
        CreatedAt = DateTime.Now;
    }

    public void Update(
        string? title = null
    )
    {
        if (title != null) UpdateTitle(title);
    }

    public void Read()
    {
        IsRead = true;
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentNullException(nameof(title));
        if (title.Length > 100) throw new ArgumentException("Довжина назви не має перевищувати 100 символів.", nameof(title));
        _title = title;
    }

    private void ValidateCreation(Guid userId, string title)
    {
        if (userId == Guid.Empty) throw new ArgumentNullException(nameof(userId));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentNullException(nameof(title));
        if (title.Length > 100) throw new ArgumentException("Довжина назви не має перевищувати 100 символів.", nameof(title));
    }
}
