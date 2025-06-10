namespace Marketplace.Application.Responses;

public class CategoryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public string Image { get; set; }
    public Guid? ParentId { get; set; }
    public string MetaTitle { get; set; }
    public string MetaImage { get; set; }
    public string MetaDescription { get; set; }
    public int ProductCount { get; set; }

    public CategoryResponse() { }

    public CategoryResponse(Guid id, string name, string slug, string description, string image, Guid? parentId, string metaTitle, string metaImage, string metaDescription, int productCount = 0)
    {
        Id = id;
        Name = name;
        Slug = slug;
        Description = description;
        Image = image;
        ParentId = parentId;
        MetaTitle = metaTitle;
        MetaImage = metaImage;
        MetaDescription = metaDescription;
        ProductCount = productCount;
    }
}

