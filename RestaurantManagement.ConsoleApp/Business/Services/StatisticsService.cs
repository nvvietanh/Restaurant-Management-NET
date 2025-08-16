using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Business.Services.Contracts;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Statistics service that demonstrates usage of LINQ, common collections,
    /// and StringBuilder to produce textual reports.
    /// </summary>
    internal class StatisticsService : IStatisticsService
    {
        private readonly IOrderRepository _orders;
        private readonly IBillRepository _bills;
        private readonly IMenuRepository _menu;

        public StatisticsService(IOrderRepository orders, IBillRepository bills, IMenuRepository menu)
        {
            _orders = orders;
            _bills = bills;
            _menu = menu;
        }

        public string BuildSummaryReport(DateTime from, DateTime to, int topN = 5)
        {
            var sb = new StringBuilder();

            // Fetch orders in range (based on OrderTime)
            var orders = _orders.GetAll()
                .Where(o => o.OrderTime.Date >= from.Date && o.OrderTime.Date <= to.Date)
                .ToList();

            // Cross-lookup related bills for those orders
            var orderIds = new HashSet<string>(orders.Select(o => o.Id));
            var bills = _bills.GetAll()
                .Where(b => orderIds.Contains(b.OrderId))
                .ToList();

            var paidBills = bills.Where(b => b.IsPaid).ToList();
            var totalRevenue = paidBills.Sum(b => b.TotalAmount);

            // Revenue by day using BillTime
            var revenueByDay = paidBills
                .GroupBy(b => b.BillTime.Date)
                .Select(g => new { Day = g.Key, Total = g.Sum(x => x.TotalAmount) })
                .OrderBy(x => x.Day)
                .ToList();

            // Build menu dictionaries for quick lookups
            var menuItems = _menu.GetAllItems().ToList();
            var menuDict = menuItems.ToDictionary(m => m.Id);
            var categories = _menu.GetAllCategories().ToList();
            var catDict = categories.ToDictionary(c => c.Id);

            // Flatten order items
            var items = orders.SelectMany(o => o.Items).ToList();

            // Top selling items (by quantity) and revenue based on OrderItem.UnitPrice
            var topItems = items
                .GroupBy(i => i.MenuItemId)
                .Select(g =>
                {
                    var has = menuDict.TryGetValue(g.Key, out var mi);
                    var qty = g.Sum(x => x.Quantity);
                    var amount = g.Sum(x => x.Quantity * x.UnitPrice);
                    return new { Id = g.Key, Name = has ? mi.Name : "Unknown", CategoryId = has ? mi.CategoryId : string.Empty, Qty = qty, Amount = amount };
                })
                .OrderByDescending(x => x.Qty)
                .Take(Math.Max(1, topN))
                .ToList();

            // Category breakdown using common collections
            var byCategory = topItems
                .GroupBy(x => x.CategoryId)
                .Select(g => new
                {
                    Category = catDict.TryGetValue(g.Key, out var cat) ? cat.Name : "Unknown",
                    Qty = g.Sum(x => x.Qty),
                    Amount = g.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Amount)
                .ToList();

            // Additional metric: table usage
            var tableUsage = orders.GroupBy(o => o.TableId).ToDictionary(g => g.Key, g => g.Count());

            // Assemble report with StringBuilder
            sb.AppendLine($"Report from {from:yyyy-MM-dd} to {to:yyyy-MM-dd}");
            sb.AppendLine($"Total revenue (paid bills): {totalRevenue:C}");
            sb.AppendLine("- Revenue by day:");
            foreach (var d in revenueByDay)
                sb.AppendLine($"  {d.Day:yyyy-MM-dd}: {d.Total:C}");

            sb.AppendLine($"- Top {Math.Max(1, topN)} items:");
            foreach (var t in topItems)
                sb.AppendLine($"  {t.Name}: {t.Qty} pcs, {t.Amount:C}");

            sb.AppendLine("- Category breakdown:");
            foreach (var c in byCategory)
                sb.AppendLine($"  {c.Category}: {c.Qty} pcs, {c.Amount:C}");

            sb.AppendLine($"Tables used: {tableUsage.Count}");

            return sb.ToString();
        }
    }
}
