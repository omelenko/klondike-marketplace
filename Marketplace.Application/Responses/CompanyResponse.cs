namespace Marketplace.Application.Responses;

public class CompanyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public string ContactEmail { get; set; }
    public string ContactPhone { get; set; }
    public string AddressRegion { get; set; }
    public string AddressStreet { get; set; }
    public string AddressCity { get; set; }
    public string AddressPostalCode { get; set; }
    public string MetaTitle { get; set; }
    public string MetaDescription { get; set; }
    public string MetaImage { get; set; }
    public bool IsApproved { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }

    public CompanyResponse() { }
    public CompanyResponse(
        Guid id,
        string name,
        string slug,
        string description,
        string imageUrl,
        string contactEmail,
        string contactPhone,
        string addressRegion,
        string addressStreet,
        string addressCity,
        string addressPostalCode,
        string metaTitle,
        string metaDescription,
        string metaImage,
        bool isApproved = false,
        bool isFeatured = false,
        DateTime? approvedAt = null,
        Guid? approvedByUserId = null
        )
    {
        Id = id;
        Name = name;
        Slug = slug;
        Description = description;
        ImageUrl = imageUrl;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        AddressRegion = addressRegion;
        AddressStreet = addressStreet;
        AddressCity = addressCity;
        AddressPostalCode = addressPostalCode;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        MetaImage = metaImage;
        IsApproved = isApproved;
        IsFeatured = isFeatured;
        ApprovedAt = approvedAt;
        ApprovedByUserId = approvedByUserId;
    }
}

