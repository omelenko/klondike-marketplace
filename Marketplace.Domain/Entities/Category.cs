using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Slug Slug { get; private set; }
    public string Description { get; private set; } // "як html"?
    public Url? Image { get; private set; }
    public Guid? ParentId { get; private set; } // сам на себе
    public Category? Parent { get; private set; }
    public ICollection<Category>? Children { get; private set; }
    public Meta Meta { get; private set; }
    private Category() { }
    public Category(
        string name, 
        Slug slug, 
        string description, 
        Guid parentId, 
        Meta meta
        )
    {
        if (parentId == Guid.Empty)
            throw new ArgumentNullException(nameof(parentId));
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
        Image = null;
        ParentId = parentId;
        Meta = meta ?? throw new ArgumentNullException(nameof(meta));
    }

    public void SetImage(Url image)
    {
        Image = image;
    }
}
