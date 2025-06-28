using MediatR;

namespace Marketplace.Application.Queries.Reports;

public class OrderReportQuery : BaseReportQuery, IRequest<ReportResult>
{
    public string? Status { get; set; }
    public Guid? UserId { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
}
