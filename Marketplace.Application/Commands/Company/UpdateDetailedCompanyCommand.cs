using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Commands.Company;

public class UpdateDetailedCompanyCommand : IRequest<DetailedCompanyResponse>
{
    public Guid Id { get; set; }

    // Company data
    public CompanyUpdateData? Company { get; set; }

    // Finance data
    public CompanyFinanceUpdateData? Finance { get; set; }

    // Schedule data
    public List<CompanyScheduleUpdateData>? Schedule { get; set; }

    public UpdateDetailedCompanyCommand()
    {
        Schedule = new List<CompanyScheduleUpdateData>();
    }
}

public class CompanyUpdateData
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? AddressRegion { get; set; }
    public string? AddressCity { get; set; }
    public string? AddressStreet { get; set; }
    public string? AddressPostalCode { get; set; }
    public string? ImageUrl { get; set; }
    public string? MetaImageUrl { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public bool IsFeatured { get; set; }
}

public class CompanyFinanceUpdateData
{
    public string? BankName { get; set; }
    public string? BankAccount { get; set; }
    public string? BankCode { get; set; }
    public string? TaxId { get; set; }
    public string? PaymentDetails { get; set; }
}

public class CompanyScheduleUpdateData
{
    public int Day { get; set; }
    public string? OpenTime { get; set; }
    public string? CloseTime { get; set; }
    public bool IsClosed { get; set; }
}
