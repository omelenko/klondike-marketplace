using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public enum ProductStatus
{
    Pending,
    Approved,
    Rejected
}
public class Product
{
    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public Company Company { get; private set; }
    public string Name { get; private set; }
    public SlugVO Slug { get; private set; }
    public string Description { get; private set; }
    public MoneyVO Price { get; private set; }
    public uint Stock { get; private set; }
    public ProductStatus Status { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; }
    public Dictionary<string, string>? Attributes { get; private set; }
    public bool IsApproved { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public User ApprovedByUser { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public MetaVO Meta { get; private set; }

    public Product() { }
    public Product(
        Guid companyId,
        string name,
        SlugVO slug,
        string description,
        MoneyVO price,
        uint stock,
        Guid categoryId,
        Dictionary<string, string>? attributes,
        MetaVO meta
        )
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentNullException(nameof(categoryId));
        if (companyId == Guid.Empty)
            throw new ArgumentNullException(nameof(companyId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        if (name.Length > 100)
            throw new ArgumentException("Ім'я не має перевищувати 100 символів.", nameof(name));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException(nameof(description));
        if (name.Length > 500)
            throw new ArgumentException("Опис не має перевищувати 500 символів.", nameof(description));
        // TODO: доробити + валідація

        Id = Guid.NewGuid();
        CompanyId = companyId;
        Name = name;
        Slug = slug;
        Description = description;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
        Attributes = attributes;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
        Meta = meta;
    }
    public void Approve(Guid approvedById)
    {
        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedByUserId = approvedById;
    }
}
