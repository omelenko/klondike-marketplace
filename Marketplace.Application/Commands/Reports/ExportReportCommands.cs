using MediatR;

namespace Marketplace.Application.Commands.Reports
{
    public abstract class BaseExportReportCommand : IRequest<ExportResult>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Format { get; set; } = "excel"; // excel, pdf, csv
        public string? CustomFilename { get; set; }
        public ExportOptions Options { get; set; } = new();
    }

    public class ExportResult
    {
        public byte[] FileContent { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }

    public class ExportOptions
    {
        public bool IncludeCharts { get; set; } = true;
        public bool IncludeRawData { get; set; } = true;
        public bool IncludeSummary { get; set; } = true;
        public bool IncludeFilters { get; set; } = true;
        
        // PDF specific options
        public string PdfOrientation { get; set; } = "portrait"; // portrait, landscape
        public string PdfPageSize { get; set; } = "a4"; // a4, letter, legal
        
        // Excel specific options
        public bool ExcelSeparateSheets { get; set; } = true;
        public bool ExcelIncludeFormulas { get; set; } = true;
        public bool ExcelIncludeCharts { get; set; } = true;
        
        // CSV specific options
        public string CsvDelimiter { get; set; } = ",";
        public string CsvEncoding { get; set; } = "UTF-8";
        public bool CsvIncludeHeaders { get; set; } = true;
    }

    // Financial Report Export
    public class ExportFinancialReportCommand : BaseExportReportCommand
    {
        public string? TransactionType { get; set; }
        public string? PaymentMethod { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string? Currency { get; set; } = "UAH";
        public bool IncludeCommissions { get; set; } = true;
        public bool IncludeRefunds { get; set; } = true;
        public string? GroupBy { get; set; } = "day";
    }

    // Sales Report Export
    public class ExportSalesReportCommand : BaseExportReportCommand
    {
        public Guid? CategoryId { get; set; }
        public Guid? SellerId { get; set; }
        public string? Region { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? ProductStatus { get; set; }
        public string? GroupBy { get; set; } = "day";
    }

    // Products Report Export
    public class ExportProductsReportCommand : BaseExportReportCommand
    {
        public Guid? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinRating { get; set; }
        public decimal? MaxRating { get; set; }
        public string? ProductStatus { get; set; }
        public bool IncludeInactive { get; set; } = false;
        public string? SortBy { get; set; } = "sales";
    }

    // Users Report Export
    public class ExportUsersReportCommand : BaseExportReportCommand
    {
        public string? UserRole { get; set; }
        public string? ActivityStatus { get; set; }
        public string? Region { get; set; }
        public int? MinOrders { get; set; }
        public int? MaxOrders { get; set; }
        public decimal? MinSpent { get; set; }
        public decimal? MaxSpent { get; set; }
        public bool IncludeInactive { get; set; } = false;
    }

    // Orders Report Export
    public class ExportOrdersReportCommand : BaseExportReportCommand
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
}
