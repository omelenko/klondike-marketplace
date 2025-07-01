using Marketplace.Application.Queries.Reports;

namespace Marketplace.Application.Services
{
    /// <summary>
    /// Mock service for generating sample report data for testing and demonstration
    /// </summary>
    public partial class MockReportsService
    {
        private readonly Random _random = new Random();

        public ReportResult GenerateFinancialReport(GetFinancialReportQuery query)
        {
            var days = (query.EndDate - query.StartDate).Days + 1;
            var dailyData = GenerateDailyFinancialData(query.StartDate, days);

            return new ReportResult
            {
                Metrics = GenerateFinancialMetrics(dailyData),
                Charts = GenerateFinancialCharts(dailyData),
                Table = GenerateFinancialTable(dailyData, query),
                Insights = GenerateFinancialInsights(dailyData),
                Summary = new ReportSummary
                {
                    Title = "Financial Report",
                    Description = $"Financial analysis for period {query.StartDate:yyyy-MM-dd} to {query.EndDate:yyyy-MM-dd}",
                    GeneratedAt = DateTime.UtcNow,
                    GenerationTime = TimeSpan.FromMilliseconds(_random.Next(500, 2000)),
                    Metadata = new Dictionary<string, object>
                    {
                        ["totalDays"] = days,
                        ["dateRange"] = $"{query.StartDate:yyyy-MM-dd} to {query.EndDate:yyyy-MM-dd}",
                        ["sampleData"] = true
                    }
                }
            };
        }

        public ReportResult GenerateSalesReport(GetSalesReportQuery query)
        {
            var days = (query.EndDate - query.StartDate).Days + 1;
            var salesData = GenerateDailySalesData(query.StartDate, days);

            return new ReportResult
            {
                Metrics = GenerateSalesMetrics(salesData),
                Charts = GenerateSalesCharts(salesData),
                Table = GenerateSalesTable(salesData, query),
                Insights = GenerateSalesInsights(salesData),
                Summary = new ReportSummary
                {
                    Title = "Sales Report",
                    Description = $"Sales analysis for period {query.StartDate:yyyy-MM-dd} to {query.EndDate:yyyy-MM-dd}",
                    GeneratedAt = DateTime.UtcNow,
                    GenerationTime = TimeSpan.FromMilliseconds(_random.Next(500, 2000))
                }
            };
        }

        private List<DailyFinancialData> GenerateDailyFinancialData(DateTime startDate, int days)
        {
            var data = new List<DailyFinancialData>();
            var baseRevenue = 50000m;

            for (int i = 0; i < days; i++)
            {
                var date = startDate.AddDays(i);
                var weekendMultiplier = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday ? 0.7m : 1.0m;
                var randomMultiplier = (decimal)(_random.NextDouble() * 0.6 + 0.7); // 0.7 to 1.3

                var revenue = baseRevenue * weekendMultiplier * randomMultiplier;
                var orders = (int)(revenue / 800); // Average order value ~800 UAH
                var commission = revenue * 0.15m;

                data.Add(new DailyFinancialData
                {
                    Date = date,
                    Revenue = revenue,
                    Orders = orders,
                    Commission = commission,
                    Refunds = revenue * (decimal)(_random.NextDouble() * 0.05), // 0-5% refunds
                    AverageOrderValue = orders > 0 ? revenue / orders : 0
                });
            }

            return data;
        }

        private List<DailySalesData> GenerateDailySalesData(DateTime startDate, int days)
        {
            var data = new List<DailySalesData>();
            var categories = new[] { "Electronics", "Clothing", "Books", "Home & Garden", "Sports" };

            for (int i = 0; i < days; i++)
            {
                var date = startDate.AddDays(i);
                
                foreach (var category in categories)
                {
                    var sales = _random.Next(10, 100);
                    var revenue = sales * _random.Next(200, 2000);

                    data.Add(new DailySalesData
                    {
                        Date = date,
                        Category = category,
                        Sales = sales,
                        Revenue = revenue,
                        Units = sales * _random.Next(1, 3)
                    });
                }
            }

            return data;
        }

        private ReportMetrics GenerateFinancialMetrics(List<DailyFinancialData> data)
        {
            var totalRevenue = data.Sum(d => d.Revenue);
            var totalOrders = data.Sum(d => d.Orders);
            var totalCommission = data.Sum(d => d.Commission);
            var totalRefunds = data.Sum(d => d.Refunds);
            var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

            return new ReportMetrics
            {
                Items = new List<MetricItem>
                {
                    new MetricItem
                    {
                        Key = "totalRevenue",
                        Label = "Total Revenue",
                        Value = totalRevenue,
                        Type = "currency",
                        Icon = "fas fa-dollar-sign",
                        ChangePercentage = (decimal)(_random.NextDouble() * 20 - 10), // -10% to +10%
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    },
                    new MetricItem
                    {
                        Key = "totalCommission",
                        Label = "Platform Commission (15%)",
                        Value = totalCommission,
                        Type = "currency",
                        Icon = "fas fa-percentage",
                        ChangePercentage = (decimal)(_random.NextDouble() * 20 - 10),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    },
                    new MetricItem
                    {
                        Key = "totalOrders",
                        Label = "Total Orders",
                        Value = totalOrders,
                        Type = "number",
                        Icon = "fas fa-shopping-cart",
                        ChangePercentage = (decimal)(_random.NextDouble() * 30 - 15),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    },
                    new MetricItem
                    {
                        Key = "averageOrderValue",
                        Label = "Average Order Value",
                        Value = averageOrderValue,
                        Type = "currency",
                        Icon = "fas fa-chart-line",
                        ChangePercentage = (decimal)(_random.NextDouble() * 15 - 7.5),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    },
                    new MetricItem
                    {
                        Key = "totalRefunds",
                        Label = "Total Refunds",
                        Value = totalRefunds,
                        Type = "currency",
                        Icon = "fas fa-undo",
                        ChangePercentage = (decimal)(_random.NextDouble() * 10 - 5),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    }
                }
            };
        }

        private ReportCharts GenerateFinancialCharts(List<DailyFinancialData> data)
        {
            var primaryChart = new ChartData
            {
                Title = "Daily Revenue Trend",
                Type = "line",
                Data = new ChartDataset
                {
                    Labels = data.Select(d => d.Date.ToString("MMM dd")).ToList(),
                    Datasets = new List<ChartSeries>
                    {
                        new ChartSeries
                        {
                            Label = "Revenue (UAH)",
                            Data = data.Select(d => d.Revenue).ToList(),
                            BorderColor = "#667eea",
                            BackgroundColor = "rgba(102, 126, 234, 0.1)",
                            Fill = true
                        },
                        new ChartSeries
                        {
                            Label = "Commission (UAH)",
                            Data = data.Select(d => d.Commission).ToList(),
                            BorderColor = "#764ba2",
                            BackgroundColor = "rgba(118, 75, 162, 0.1)",
                            Fill = false
                        }
                    }
                }
            };

            var paymentMethods = new[] { "Credit Card", "PayPal", "Bank Transfer", "Cash on Delivery" };
            var paymentData = paymentMethods.Select(method => (decimal)_random.Next(20, 40)).ToList();

            var secondaryChart = new ChartData
            {
                Title = "Revenue by Payment Method",
                Type = "doughnut",
                Data = new ChartDataset
                {
                    Labels = paymentMethods.ToList(),
                    Datasets = new List<ChartSeries>
                    {
                        new ChartSeries
                        {
                            Label = "Percentage",
                            Data = paymentData,
                            BackgroundColors = new List<string> { "#667eea", "#764ba2", "#f093fb", "#f5576c" }
                        }
                    }
                }
            };

            return new ReportCharts
            {
                Primary = primaryChart,
                Secondary = secondaryChart
            };
        }

        private ReportTable GenerateFinancialTable(List<DailyFinancialData> data, GetFinancialReportQuery query)
        {
            var tableData = data
                .OrderByDescending(d => d.Date)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(d => new Dictionary<string, object>
                {
                    ["date"] = d.Date,
                    ["revenue"] = d.Revenue,
                    ["orders"] = d.Orders,
                    ["commission"] = d.Commission,
                    ["refunds"] = d.Refunds,
                    ["averageOrderValue"] = d.AverageOrderValue
                })
                .ToList();

            return new ReportTable
            {
                Title = "Daily Financial Summary",
                Columns = new List<TableColumn>
                {
                    new TableColumn { Key = "date", Label = "Date", Type = "date", Sortable = true },
                    new TableColumn { Key = "revenue", Label = "Revenue", Type = "currency", Sortable = true },
                    new TableColumn { Key = "orders", Label = "Orders", Type = "number", Sortable = true },
                    new TableColumn { Key = "commission", Label = "Commission", Type = "currency", Sortable = true },
                    new TableColumn { Key = "refunds", Label = "Refunds", Type = "currency", Sortable = true },
                    new TableColumn { Key = "averageOrderValue", Label = "Avg Order Value", Type = "currency", Sortable = true }
                },
                Data = tableData,
                TotalCount = data.Count,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        private List<ReportInsight> GenerateFinancialInsights(List<DailyFinancialData> data)
        {
            var insights = new List<ReportInsight>();
            var totalRevenue = data.Sum(d => d.Revenue);
            var averageRevenue = data.Average(d => d.Revenue);

            var bestDay = data.OrderByDescending(d => d.Revenue).First();
            insights.Add(new ReportInsight
            {
                Title = "Best Performing Day",
                Description = $"{bestDay.Date:MMMM dd} was the best performing day with {bestDay.Revenue:C} UAH in revenue.",
                Type = "positive",
                Icon = "fas fa-star",
                Priority = 5
            });

            var refundRate = totalRevenue > 0 ? data.Sum(d => d.Refunds) / totalRevenue * 100 : 0;
            if (refundRate > 5)
            {
                insights.Add(new ReportInsight
                {
                    Title = "High Refund Rate",
                    Description = $"Refund rate of {refundRate:F1}% is above the recommended threshold of 5%.",
                    Type = "warning",
                    Icon = "fas fa-exclamation-triangle",
                    Priority = 4
                });
            }

            return insights;
        }

        private ReportMetrics GenerateSalesMetrics(List<DailySalesData> data)
        {
            var totalSales = data.Sum(d => d.Sales);
            var totalRevenue = data.Sum(d => d.Revenue);
            var totalUnits = data.Sum(d => d.Units);

            return new ReportMetrics
            {
                Items = new List<MetricItem>
                {
                    new MetricItem
                    {
                        Key = "totalSales",
                        Label = "Total Sales",
                        Value = totalSales,
                        Type = "number",
                        Icon = "fas fa-chart-line",
                        ChangePercentage = (decimal)(_random.NextDouble() * 20 - 10),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    },
                    new MetricItem
                    {
                        Key = "totalRevenue",
                        Label = "Sales Revenue",
                        Value = totalRevenue,
                        Type = "currency",
                        Icon = "fas fa-dollar-sign",
                        ChangePercentage = (decimal)(_random.NextDouble() * 20 - 10),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    },
                    new MetricItem
                    {
                        Key = "totalUnits",
                        Label = "Units Sold",
                        Value = totalUnits,
                        Type = "number",
                        Icon = "fas fa-box",
                        ChangePercentage = (decimal)(_random.NextDouble() * 25 - 12.5),
                        Trend = _random.Next(0, 3) switch { 0 => "positive", 1 => "negative", _ => "neutral" }
                    }
                }
            };
        }

        private ReportCharts GenerateSalesCharts(List<DailySalesData> data)
        {
            var categoryData = data
                .GroupBy(d => d.Category)
                .Select(g => new { Category = g.Key, Revenue = g.Sum(d => d.Revenue) })
                .OrderByDescending(x => x.Revenue)
                .ToList();

            var primaryChart = new ChartData
            {
                Title = "Sales by Category",
                Type = "bar",
                Data = new ChartDataset
                {
                    Labels = categoryData.Select(d => d.Category).ToList(),
                    Datasets = new List<ChartSeries>
                    {
                        new ChartSeries
                        {
                            Label = "Revenue (UAH)",
                            Data = categoryData.Select(d => d.Revenue).ToList(),
                            BackgroundColor = "rgba(102, 126, 234, 0.8)",
                            BorderColor = "#667eea",
                            BorderWidth = 1
                        }
                    }
                }
            };

            return new ReportCharts
            {
                Primary = primaryChart
            };
        }

        private ReportTable GenerateSalesTable(List<DailySalesData> data, GetSalesReportQuery query)
        {
            var tableData = data
                .GroupBy(d => d.Category)
                .Select(g => new Dictionary<string, object>
                {
                    ["category"] = g.Key,
                    ["sales"] = g.Sum(d => d.Sales),
                    ["revenue"] = g.Sum(d => d.Revenue),
                    ["units"] = g.Sum(d => d.Units),
                    ["averagePrice"] = g.Sum(d => d.Revenue) / Math.Max(g.Sum(d => d.Units), 1)
                })
                .OrderByDescending(d => (decimal)d["revenue"])
                .ToList();

            return new ReportTable
            {
                Title = "Sales by Category",
                Columns = new List<TableColumn>
                {
                    new TableColumn { Key = "category", Label = "Category", Type = "text", Sortable = true },
                    new TableColumn { Key = "sales", Label = "Sales", Type = "number", Sortable = true },
                    new TableColumn { Key = "revenue", Label = "Revenue", Type = "currency", Sortable = true },
                    new TableColumn { Key = "units", Label = "Units", Type = "number", Sortable = true },
                    new TableColumn { Key = "averagePrice", Label = "Avg Price", Type = "currency", Sortable = true }
                },
                Data = tableData,
                TotalCount = tableData.Count,
                Page = 1,
                PageSize = 50
            };
        }

        private List<ReportInsight> GenerateSalesInsights(List<DailySalesData> data)
        {
            var insights = new List<ReportInsight>();
            
            var topCategory = data
                .GroupBy(d => d.Category)
                .OrderByDescending(g => g.Sum(d => d.Revenue))
                .First();

            insights.Add(new ReportInsight
            {
                Title = "Top Performing Category",
                Description = $"{topCategory.Key} is the top performing category with {topCategory.Sum(d => d.Revenue):C} UAH in revenue.",
                Type = "positive",
                Icon = "fas fa-trophy",
                Priority = 5
            });

            return insights;
        }
    }

    // Helper classes for mock data
    public class DailyFinancialData
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
        public decimal Commission { get; set; }
        public decimal Refunds { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class DailySalesData
    {
        public DateTime Date { get; set; }
        public string Category { get; set; } = string.Empty;
        public int Sales { get; set; }
        public decimal Revenue { get; set; }
        public int Units { get; set; }
    }


}
