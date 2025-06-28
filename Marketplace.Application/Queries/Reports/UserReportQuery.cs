using MediatR;

namespace Marketplace.Application.Queries.Reports;

public class UserReportQuery : BaseReportQuery, IRequest<ReportResult>
{
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? RegistrationDateFrom { get; set; }
    public DateTime? RegistrationDateTo { get; set; }
}
