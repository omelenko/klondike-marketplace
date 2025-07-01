using MediatR;

namespace Marketplace.Application.Queries.Reports;

public class SalesReportQuery : BaseReportQuery, IRequest<ReportResult>
{
    public string? ProductCategory { get; set; }
    public string? CompanyId { get; set; }
    public decimal? MinOrderValue { get; set; }
    public decimal? MaxOrderValue { get; set; }
}
