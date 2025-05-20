namespace Marketplace.Domain.Entities;

public class Notification : IEntity
{
    private string _title;
    private string _text;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string Title
    {
        get => _title;
        set => UpdateTitle(value);
    }
    public string Text
    {
        get => _text;
        set => UpdateText(value);
    }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    private Notification() { } // Для EF Core

    public Notification(
        Guid userId,
        string title,
        string text
    )
    {
        ValidateCreation(userId, title, text);

        Id = Guid.NewGuid();
        UserId = userId;
        Title = title;
        Text = text;
        IsRead = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string? title = null

    )
    {
        if (title != null) UpdateTitle(title);
    }

    public void MarkAsRead()
    {
        IsRead = true;
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentNullException(nameof(title));
        if (title.Length > 100) throw new ArgumentException("Довжина назви не має перевищувати 100 символів.", nameof(title));
        _title = title;
    }
    public void UpdateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentNullException(nameof(text));
        if (text.Length > 500) throw new ArgumentException("Довжина тексту не має перевищувати 500 символів.", nameof(text));
        _text = text;
    }

    private void ValidateCreation(Guid userId, string title, string text)
    {
        if (userId == Guid.Empty) throw new ArgumentNullException(nameof(userId));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentNullException(nameof(title));
        if (title.Length > 100) throw new ArgumentException("Довжина назви не має перевищувати 100 символів.", nameof(title));
        if (text.Length > 500) throw new ArgumentException("Довжина тексту не має перевищувати 500 символів.", nameof(text));
    }
}
