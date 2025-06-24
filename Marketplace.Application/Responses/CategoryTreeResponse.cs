namespace Marketplace.Application.Responses;

public class CategoryTreeResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public string Image { get; set; }
    public Guid? ParentId { get; set; }
    public int ProductCount { get; set; }
    public int Level { get; set; }
    public List<CategoryTreeResponse> Children { get; set; } = new();

    public CategoryTreeResponse() { }

    public CategoryTreeResponse(
        Guid id, 
        string name, 
        string slug, 
        string description, 
        string image, 
        Guid? parentId, 
        int productCount, 
        int level)
    {
        Id = id;
        Name = name;
        Slug = slug;
        Description = description;
        Image = image;
        ParentId = parentId;
        ProductCount = productCount;
        Level = level;
        Children = new List<CategoryTreeResponse>();
    }
}
