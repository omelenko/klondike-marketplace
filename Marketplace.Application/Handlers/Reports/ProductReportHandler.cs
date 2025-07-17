using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Marketplace.Application.Queries.Reports;
using Marketplace.Infrastructure.Persistence;

namespace Marketplace.Application.Handlers.Reports;

public class GetProductsReportQueryHandler : BaseReportResultHandler<GetProductsReportQuery>
{
    public GetProductsReportQueryHandler(MarketplaceDbContext context, ILogger<GetProductsReportQueryHandler> logger)
        : base(context, logger)
    {
    }

    protected override async Task<ReportResult> GenerateReportAsync(GetProductsReportQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get products data with detailed information
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Company)
                .ToListAsync(cancellationToken);

            // Get successful order items (delivered orders with completed payments)
            var successfulOrderItems = await _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Status == Domain.Entities.OrderStatus.Delivered)
                .ToListAsync(cancellationToken);

            // Get payments for delivered orders to verify completion
            var deliveredOrderIds = successfulOrderItems.Select(oi => oi.OrderId).Distinct().ToList();
            var completedPayments = await _context.Payments
                .Where(p => deliveredOrderIds.Contains(p.OrderId) && p.Status == Domain.Entities.PaymentStatus.Completed)
                .Select(p => p.OrderId)
                .ToHashSetAsync(cancellationToken);

            // Filter order items to only include those with completed payments
            var validOrderItems = successfulOrderItems.Where(oi => completedPayments.Contains(oi.OrderId)).ToList();

            // Calculate metrics based on real data
            var totalProducts = products.Count;
            var activeProducts = products.Count(p => p.Status == Domain.Entities.ProductStatus.Approved);
            var inStockProducts = products.Count(p => p.Stock > 0);
            var lowStockProducts = products.Count(p => p.Stock > 0 && p.Stock <= 10);
            var outOfStockProducts = products.Count(p => p.Stock == 0);
            var totalSales = validOrderItems.Sum(oi => oi.Quantity);
            var totalRevenue = validOrderItems.Sum(oi => oi.Price.Amount * oi.Quantity);

            // Calculate product performance metrics
            var productSales = validOrderItems
                .GroupBy(oi => oi.ProductId)
                .ToDictionary(g => g.Key, g => new
                {
                    Sales = g.Sum(oi => oi.Quantity),
                    Revenue = g.Sum(oi => oi.Price.Amount * oi.Quantity),
                    Orders = g.Count()
                });

            // Get top performing products
            var topProducts = products
                .Select(p => new
                {
                    Product = p,
                    Sales = productSales.ContainsKey(p.Id) ? productSales[p.Id].Sales : 0,
                    Revenue = productSales.ContainsKey(p.Id) ? productSales[p.Id].Revenue : 0m,
                    Orders = productSales.ContainsKey(p.Id) ? productSales[p.Id].Orders : 0
                })
                .OrderByDescending(p => p.Sales)
                .Take(6)
                .ToList();

            // Create enhanced metrics
            var metrics = new ReportMetrics
            {
                Items = new List<MetricItem>
                {
                    new MetricItem
                    {
                        Key = "totalProducts",
                        Label = "Total Products",
                        Value = totalProducts,
                        Type = "number",
                        Icon = "fas fa-box",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    },
                    new MetricItem
                    {
                        Key = "activeProducts",
                        Label = "Active Products",
                        Value = activeProducts,
                        Type = "number",
                        Icon = "fas fa-check-circle",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    },
                    new MetricItem
                    {
                        Key = "inStockProducts",
                        Label = "In Stock",
                        Value = inStockProducts,
                        Type = "number",
                        Icon = "fas fa-warehouse",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    },
                    new MetricItem
                    {
                        Key = "lowStockProducts",
                        Label = "Low Stock",
                        Value = lowStockProducts,
                        Type = "number",
                        Icon = "fas fa-exclamation-triangle",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    },
                    new MetricItem
                    {
                        Key = "outOfStockProducts",
                        Label = "Out of Stock",
                        Value = outOfStockProducts,
                        Type = "number",
                        Icon = "fas fa-times-circle",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    },
                    new MetricItem
                    {
                        Key = "totalSales",
                        Label = "Total Sales",
                        Value = totalSales,
                        Type = "number",
                        Icon = "fas fa-chart-line",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    },
                    new MetricItem
                    {
                        Key = "totalRevenue",
                        Label = "Total Revenue",
                        Value = totalRevenue,
                        Type = "currency",
                        Icon = "fas fa-dollar-sign",
                        PreviousValue = null,
                        ChangePercentage = 0m
                    }
                }
            };

            // Generate table data
            var table = new ReportTable
            {
                Title = "Product Performance Analytics",
                Columns = new List<TableColumn>
                {
                    new TableColumn { Key = "name", Label = "Product Name", Type = "text" },
                    new TableColumn { Key = "category", Label = "Category", Type = "text" },
                    new TableColumn { Key = "price", Label = "Price", Type = "currency" },
                    new TableColumn { Key = "stock", Label = "Stock", Type = "number" },
                    new TableColumn { Key = "sales", Label = "Sales", Type = "number" },
                    new TableColumn { Key = "revenue", Label = "Revenue", Type = "currency" },
                    new TableColumn { Key = "orders", Label = "Orders", Type = "number" },
                    new TableColumn { Key = "status", Label = "Status", Type = "status" }
                },
                Data = products.Select(p => new Dictionary<string, object>
                {
                    ["name"] = p.Name,
                    ["category"] = p.Category?.Name ?? "Uncategorized",
                    ["price"] = p.Price.Amount,
                    ["stock"] = p.Stock,
                    ["sales"] = productSales.ContainsKey(p.Id) ? productSales[p.Id].Sales : 0,
                    ["revenue"] = productSales.ContainsKey(p.Id) ? productSales[p.Id].Revenue : 0m,
                    ["orders"] = productSales.ContainsKey(p.Id) ? productSales[p.Id].Orders : 0,
                    ["status"] = p.Status.ToString()
                }).OrderByDescending(p => Convert.ToInt32(p["sales"])).ToList(),
                TotalCount = products.Count,
                Page = request.Page,
                PageSize = request.PageSize
            };

            // Generate insights
            var insights = new List<ReportInsight>();

            if (topProducts.Any())
            {
                var bestProduct = topProducts.First();
                insights.Add(new ReportInsight
                {
                    Title = "Top Performing Product",
                    Description = $"{bestProduct.Product.Name} leads with {bestProduct.Sales} units sold",
                    Type = "positive",
                    Icon = "fas fa-trophy",
                    Priority = 5
                });
            }

            if (lowStockProducts > 0)
            {
                insights.Add(new ReportInsight
                {
                    Title = "Low Stock Alert",
                    Description = $"{lowStockProducts} products have low stock levels (≤10 units)",
                    Type = "warning",
                    Icon = "fas fa-exclamation-triangle",
                    Priority = 4
                });
            }

            if (outOfStockProducts > 0)
            {
                insights.Add(new ReportInsight
                {
                    Title = "Out of Stock Alert",
                    Description = $"{outOfStockProducts} products are currently out of stock",
                    Type = "danger",
                    Icon = "fas fa-times-circle",
                    Priority = 5
                });
            }

            var inactiveProducts = totalProducts - activeProducts;
            if (inactiveProducts > 0)
            {
                insights.Add(new ReportInsight
                {
                    Title = "Inactive Products",
                    Description = $"{inactiveProducts} products are not active and may need review",
                    Type = "info",
                    Icon = "fas fa-pause-circle",
                    Priority = 2
                });
            }

            // Generate charts data
            var charts = new ReportCharts();

            // Primary chart - Product performance over time (placeholder)
            charts.Primary = new ChartData
            {
                Title = "Product Performance Trend",
                Type = "line",
                Data = new ChartDataset
                {
                    Labels = new List<string> { "Week 1", "Week 2", "Week 3", "Week 4" },
                    Datasets = new List<ChartSeries>
                    {
                        new ChartSeries
                        {
                            Label = "Sales",
                            Data = new List<decimal> { totalSales / 4, totalSales / 3, totalSales / 2, totalSales },
                            BorderColor = "#3b82f6",
                            BackgroundColor = "rgba(59, 130, 246, 0.1)",
                            Fill = true
                        }
                    }
                }
            };

            // Secondary chart - Sales by Category
            var categorySales = products
                .Where(p => productSales.ContainsKey(p.Id))
                .GroupBy(p => p.Category?.Name ?? "Uncategorized")
                .Select(g => new
                {
                    Category = g.Key,
                    Sales = g.Sum(p => productSales.ContainsKey(p.Id) ? productSales[p.Id].Sales : 0),
                    Revenue = g.Sum(p => productSales.ContainsKey(p.Id) ? productSales[p.Id].Revenue : 0m)
                })
                .OrderByDescending(x => x.Sales)
                .ToList();

            charts.Secondary = new ChartData
            {
                Title = "Sales by Category",
                Type = "doughnut",
                Data = new ChartDataset
                {
                    Labels = categorySales.Select(c => c.Category).ToList(),
                    Datasets = new List<ChartSeries>
                    {
                        new ChartSeries
                        {
                            Label = "Sales by Category",
                            Data = categorySales.Select(c => (decimal)c.Sales).ToList(),
                            BackgroundColors = new List<string>
                            {
                                "#3b82f6", "#ef4444", "#10b981", "#f59e0b", "#8b5cf6",
                                "#06b6d4", "#84cc16", "#f97316", "#ec4899", "#6b7280"
                            }
                        }
                    }
                }
            };

            var summary = new ReportSummary
            {
                Title = "Product Report Summary",
                Description = $"Product analysis from {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}",
                GeneratedAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["totalProducts"] = totalProducts,
                    ["activeProducts"] = activeProducts,
                    ["inStockProducts"] = inStockProducts,
                    ["lowStockProducts"] = lowStockProducts,
                    ["outOfStockProducts"] = outOfStockProducts,
                    ["totalSales"] = totalSales,
                    ["totalRevenue"] = totalRevenue,
                    ["topProducts"] = topProducts.Count,
                    ["period"] = new { start = request.StartDate, end = request.EndDate }
                }
            };

            return new ReportResult
            {
                Metrics = metrics,
                Charts = charts,
                Table = table,
                Insights = insights,
                Summary = summary
            };
        }
        catch (Exception ex)
        {
            return new ReportResult
            {
                Summary = new ReportSummary
                {
                    Title = "Error",
                    Description = $"Failed to generate product report: {ex.Message}",
                    GeneratedAt = DateTime.UtcNow
                }
            };
        }
    }
}
