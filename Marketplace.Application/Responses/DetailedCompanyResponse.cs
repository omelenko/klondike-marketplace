namespace Marketplace.Application.Responses;

public class DetailedCompanyResponse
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
    
    // Finance Information
    public CompanyFinanceResponse Finance { get; set; }
    
    // Schedule Information
    public List<CompanyScheduleResponse> Schedule { get; set; }

    public DetailedCompanyResponse()
    {
        Schedule = new List<CompanyScheduleResponse>();
    }
}
