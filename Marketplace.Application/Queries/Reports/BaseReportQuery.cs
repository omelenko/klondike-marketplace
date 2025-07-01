using MediatR;

namespace Marketplace.Application.Queries.Reports
{
    public abstract class BaseReportQuery : IRequest<ReportResult>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; } = "asc";
    }

    public class ReportResult
    {
        public ReportMetrics Metrics { get; set; } = new();
        public ReportCharts Charts { get; set; } = new();
        public ReportTable Table { get; set; } = new();
        public List<ReportInsight> Insights { get; set; } = new();
        public ReportSummary Summary { get; set; } = new();
    }

    public class ReportMetrics
    {
        public List<MetricItem> Items { get; set; } = new();
    }

    public class MetricItem
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public object Value { get; set; } = 0;
        public string Type { get; set; } = "number"; // number, currency, percentage
        public string Icon { get; set; } = string.Empty;
        public object? PreviousValue { get; set; }
        public decimal? ChangePercentage { get; set; }
        public string? Trend { get; set; } // positive, negative, neutral
    }

    public class ReportCharts
    {
        public ChartData? Primary { get; set; }
        public ChartData? Secondary { get; set; }
        public List<ChartData> Additional { get; set; } = new();
    }

    public class ChartData
    {
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = "line"; // line, bar, pie, doughnut, area
        public ChartDataset Data { get; set; } = new();
        public Dictionary<string, object> Options { get; set; } = new();
    }

    public class ChartDataset
    {
        public List<string> Labels { get; set; } = new();
        public List<ChartSeries> Datasets { get; set; } = new();
    }

    public class ChartSeries
    {
        public string Label { get; set; } = string.Empty;
        public List<decimal> Data { get; set; } = new();
        public string BackgroundColor { get; set; } = string.Empty;
        public string BorderColor { get; set; } = string.Empty;
        public List<string>? BackgroundColors { get; set; }
        public List<string>? BorderColors { get; set; }
        public int BorderWidth { get; set; } = 1;
        public bool Fill { get; set; } = false;
    }

    public class ReportTable
    {
        public string Title { get; set; } = string.Empty;
        public List<TableColumn> Columns { get; set; } = new();
        public List<Dictionary<string, object>> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class TableColumn
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Type { get; set; } = "text"; // text, number, currency, percentage, date, status
        public bool Sortable { get; set; } = true;
        public string? Class { get; set; }
        public int? Width { get; set; }
    }

    public class ReportInsight
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = "info"; // positive, negative, warning, info
        public string Icon { get; set; } = "fas fa-info-circle";
        public int Priority { get; set; } = 1; // 1-5, higher is more important
    }

    public class ReportSummary
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public string GeneratedBy { get; set; } = string.Empty;
        public TimeSpan GenerationTime { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();
    }

    // Specific report query classes
    public class GetFinancialReportQuery : BaseReportQuery
    {
        public string? TransactionType { get; set; } // sale, refund, commission
        public string? PaymentMethod { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string? Currency { get; set; } = "UAH";
        public bool IncludeCommissions { get; set; } = true;
        public bool IncludeRefunds { get; set; } = true;
        public string? GroupBy { get; set; } = "day"; // day, week, month
    }

    public class GetSalesReportQuery : BaseReportQuery
    {
        public Guid? CategoryId { get; set; }
        public Guid? SellerId { get; set; }
        public string? Region { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? ProductStatus { get; set; }
        public string? GroupBy { get; set; } = "day"; // day, week, month, category, seller
    }

    public class GetProductsReportQuery : BaseReportQuery
    {
        public Guid? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinRating { get; set; }
        public decimal? MaxRating { get; set; }
        public string? ProductStatus { get; set; }
        public bool IncludeInactive { get; set; } = false;
        public new string? SortBy { get; set; } = "sales"; // sales, views, rating, price
    }

    public class GetUsersReportQuery : BaseReportQuery
    {
        public string? UserRole { get; set; } // buyer, seller, seller_owner, admin
        public string? ActivityStatus { get; set; } // active, inactive
        public string? Region { get; set; }
        public int? MinOrders { get; set; }
        public int? MaxOrders { get; set; }
        public decimal? MinSpent { get; set; }
        public decimal? MaxSpent { get; set; }
        public bool IncludeInactive { get; set; } = false;
    }

    public class GetOrdersReportQuery : BaseReportQuery
    {
        public string? OrderStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShippingMethod { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public int? MinItems { get; set; }
        public int? MaxItems { get; set; }
        public string? Region { get; set; }
        public bool IncludeCancelled { get; set; } = true;
    }

    public class GetDashboardSummaryQuery : IRequest<DashboardSummaryResult>
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class DashboardSummaryResult
    {
        public List<MetricItem> KeyMetrics { get; set; } = new();
        public List<ChartData> QuickCharts { get; set; } = new();
        public List<ReportInsight> TopInsights { get; set; } = new();
        public Dictionary<string, object> Summary { get; set; } = new();
    }

    public class GetComparisonDataQuery : IRequest<ComparisonResult>
    {
        public DateTime CurrentStartDate { get; set; }
        public DateTime CurrentEndDate { get; set; }
        public DateTime PreviousStartDate { get; set; }
        public DateTime PreviousEndDate { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public List<string> Metrics { get; set; } = new();
    }

    public class ComparisonResult
    {
        public List<ComparisonMetric> Metrics { get; set; } = new();
        public ChartData ComparisonChart { get; set; } = new();
        public List<ReportInsight> Insights { get; set; } = new();
    }

    public class ComparisonMetric
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public object CurrentValue { get; set; } = 0;
        public object PreviousValue { get; set; } = 0;
        public decimal ChangeAmount { get; set; }
        public decimal ChangePercentage { get; set; }
        public string Trend { get; set; } = "neutral";
        public string Type { get; set; } = "number";
    }
}
