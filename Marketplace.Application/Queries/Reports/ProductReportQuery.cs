using MediatR;

namespace Marketplace.Application.Queries.Reports;

public class ProductReportQuery : BaseReportQuery, IRequest<ReportResult>
{
    public string? Category { get; set; }
    public string? Status { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
