using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record Meta
{
    public string Title { get; init; }
    public string Description { get; init; }
    public Url? Image { get; init; }

    private Meta() { }

    public Meta(string title, string description, Url? image = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Мета заголовок не може бути пустим.");
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Мета опис не може бути пустим.");

        Title = title;
        Description = description;
        Image = image;
    }

    public override string ToString() => $"{Title} - {Description}";
}
