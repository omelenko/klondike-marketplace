using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Application.Queries.Reports;

namespace Marketplace.Application.Handlers.Reports;

public class GetSalesReportQueryHandler : BaseReportResultHandler<GetSalesReportQuery>
{
    public GetSalesReportQueryHandler(MarketplaceDbContext context, ILogger<GetSalesReportQueryHandler> logger)
        : base(context, logger)
    {
    }

    protected override async Task<ReportResult> GenerateReportAsync(GetSalesReportQuery request, CancellationToken cancellationToken)
    {
        // Get only delivered orders with completed payments for sales calculation
        var allOrders = await GetOrdersInRangeAsync(request.StartDate, request.EndDate, cancellationToken);

        // Filter for successful sales (Delivered orders with Completed payments)
        var deliveredOrders = allOrders.Where(o => o.Status == Domain.Entities.OrderStatus.Delivered).ToList();

        // Get payments for delivered orders to check payment status
        var deliveredOrderIds = deliveredOrders.Select(o => o.Id).ToList();
        var payments = await _context.Payments
            .Where(p => deliveredOrderIds.Contains(p.OrderId) && p.Status == Domain.Entities.PaymentStatus.Completed)
            .ToListAsync(cancellationToken);

        var completedPaymentOrderIds = payments.Select(p => p.OrderId).ToHashSet();
        var successfulOrders = deliveredOrders.Where(o => completedPaymentOrderIds.Contains(o.Id)).ToList();

        var orderIds = successfulOrders.Select(o => o.Id).ToList();
        var orderItems = await GetOrderItemsAsync(orderIds, cancellationToken);

        // Calculate metrics based on successful sales only
        var totalSales = orderItems.Sum(oi => oi.Quantity);
        var totalRevenue = successfulOrders.Sum(o => o.TotalPrice.Amount);
        var totalOrders = successfulOrders.Count;
        var averageOrderValue = SafeAverage(totalRevenue, totalOrders);

            // Get top selling products
            var topProducts = orderItems
                .GroupBy(oi => new { oi.Product.Id, oi.Product.Name })
                .Select(g => new
                {
                    ProductId = g.Key.Id,
                    ProductName = g.Key.Name,
                    TotalSold = g.Sum(oi => oi.Quantity),
                    Revenue = g.Sum(oi => oi.Price.Amount * oi.Quantity)
                })
                .OrderByDescending(p => p.TotalSold)
                .Take(10)
                .ToList();

        // Create metrics using base class helper methods
        var metrics = new ReportMetrics
        {
            Items = new List<MetricItem>
            {
                CreateMetric("total_sales", "Total Sales", totalSales, "number", "fas fa-shopping-cart"),
                CreateMetric("total_revenue", "Total Revenue", totalRevenue, "currency", "fas fa-dollar-sign"),
                CreateMetric("total_orders", "Total Orders", totalOrders, "number", "fas fa-receipt"),
                CreateMetric("average_order_value", "Average Order Value", averageOrderValue, "currency", "fas fa-chart-line")
            }
        };

            // Create table data with more detailed product information
            var topProductIds = topProducts
                .OrderByDescending(tp => tp.TotalSold)
                .Take(10)
                .Select(tp => tp.ProductId)
                .ToList();

            var detailedProducts = await _context.Products
                .Where(p => topProductIds.Contains(p.Id))
                .Include(p => p.Category)
                .ToListAsync(cancellationToken);

            var detailedProductsWithSales = detailedProducts.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                Category = p.Category?.Name ?? "Uncategorized",
                Views = 0, // Placeholder - would need view tracking
                Sales = topProducts.FirstOrDefault(tp => tp.ProductId == p.Id)?.TotalSold ?? 0,
                Revenue = topProducts.FirstOrDefault(tp => tp.ProductId == p.Id)?.Revenue ?? 0m,
                Rating = 0.0, // Placeholder - would need rating calculation
                Stock = p.Stock
            }).OrderByDescending(p => p.Sales).ToList();

            // Create charts
            var charts = new ReportCharts
            {
                Primary = new ChartData
                {
                    Title = "Top Selling Products",
                    Type = "bar",
                    Data = new ChartDataset
                    {
                        Labels = detailedProductsWithSales.Take(10).Select(p => p.Name).ToList(),
                        Datasets = new List<ChartSeries>
                        {
                            new ChartSeries
                            {
                                Label = "Units Sold",
                                Data = detailedProductsWithSales.Take(10).Select(p => (decimal)p.Sales).ToList(),
                                BackgroundColor = "#3B82F6",
                                BorderColor = "#1E40AF"
                            }
                        }
                    }
                }
            };

            var table = new ReportTable
            {
                Title = "Product Sales Details",
                Columns = new List<TableColumn>
                {
                    new TableColumn { Key = "product_name", Label = "Product", Type = "text" },
                    new TableColumn { Key = "category", Label = "Category", Type = "text" },
                    new TableColumn { Key = "views", Label = "Views", Type = "number" },
                    new TableColumn { Key = "sales", Label = "Sales", Type = "number" },
                    new TableColumn { Key = "revenue", Label = "Revenue", Type = "currency" },
                    new TableColumn { Key = "rating", Label = "Rating", Type = "text" },
                    new TableColumn { Key = "stock", Label = "Stock", Type = "number" }
                },
                Data = detailedProductsWithSales.Select(p => new Dictionary<string, object>
                {
                    ["product_name"] = p.Name,
                    ["category"] = p.Category,
                    ["views"] = p.Views,
                    ["sales"] = p.Sales,
                    ["revenue"] = p.Revenue,
                    ["rating"] = "N/A", // Placeholder
                    ["stock"] = p.Stock
                }).ToList(),
                TotalCount = detailedProductsWithSales.Count,
                Page = request.Page,
                PageSize = request.PageSize
            };

            // Create insights
            var insights = new List<ReportInsight>();
            if (detailedProductsWithSales.Any())
            {
                var bestProduct = detailedProductsWithSales.First();
                insights.Add(new ReportInsight
                {
                    Title = "Best Selling Product",
                    Description = $"{bestProduct.Name} sold {bestProduct.Sales} units",
                    Type = "positive",
                    Icon = "fas fa-trophy",
                    Priority = 5
                });
            }

        // Create summary using base class helper method
        var summary = CreateSummary(
            "Sales Report Summary",
            $"Sales analysis from {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}",
            new Dictionary<string, object>
            {
                ["total_products"] = detailedProductsWithSales.Count,
                ["date_range"] = $"{request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}"
            });

        return new ReportResult
        {
            Metrics = metrics,
            Charts = charts,
            Table = table,
            Insights = insights,
            Summary = summary
        };
    }
}
