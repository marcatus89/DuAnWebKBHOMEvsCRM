// File: Services/DashboardService.cs
using DoAnTotNghiep.Data;
using DoAnTotNghiep.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoAnTotNghiep.Services
{
    public class DashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStats> GetDashboardStatsAsync(DateTime startDate, DateTime endDate)
        {
            var inclusiveEndDate = endDate.Date.AddDays(1).AddTicks(-1);

            var stats = new DashboardStats
            {
                // ✅ Ép kiểu decimal → double để SQLite có thể SUM
                TotalRevenue = (decimal)await _context.Orders
                    .Where(o => o.Status == "Hoàn thành" && o.OrderDate >= startDate && o.OrderDate <= inclusiveEndDate)
                    .SumAsync(o => (double)o.TotalAmount),

                TotalOrders = await _context.Orders
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= inclusiveEndDate)
                    .CountAsync(),

                PendingOrders = await _context.Orders
                    .Where(o => o.Status == "Chờ xử lý" && o.OrderDate >= startDate && o.OrderDate <= inclusiveEndDate)
                    .CountAsync(),

                NewCustomers = await _context.Users
                    .CountAsync(u => u.EmailConfirmed),

                CancelledOrdersThisMonth = await _context.Orders
                    .Where(o => o.Status == "Đã hủy" && o.OrderDate >= startDate && o.OrderDate <= inclusiveEndDate)
                    .CountAsync(),

                // ✅ Fix tương tự
                CancelledOrdersValueThisMonth = (decimal)await _context.Orders
                    .Where(o => o.Status == "Đã hủy" && o.OrderDate >= startDate && o.OrderDate <= inclusiveEndDate)
                    .SumAsync(o => (double)o.TotalAmount)
            };

            return stats;
        }

        public async Task<RevenueChartData> GetRevenueByMonthAsync(int year)
        {
            var monthlyRevenue = await _context.Orders
                .Where(o => o.Status == "Hoàn thành" && o.OrderDate.Year == year)
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = (decimal)g.Sum(o => (double)o.TotalAmount)
                })
                .OrderBy(x => x.Month)
                .ToListAsync();

            var chartData = new RevenueChartData();
            var monthNames = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedMonthNames;

            for (int i = 1; i <= 12; i++)
            {
                chartData.Labels.Add(monthNames[i - 1]);
                var monthData = monthlyRevenue.FirstOrDefault(m => m.Month == i);
                chartData.Data.Add(monthData?.Revenue ?? 0);
            }

            return chartData;
        }

        public async Task<List<TopProductData>> GetTopSellingProductsAsync(int count, DateTime startDate, DateTime endDate)
        {
            var inclusiveEndDate = endDate.Date.AddDays(1).AddTicks(-1);
            var topProducts = await _context.OrderDetails
                .Where(od => od.Order.OrderDate >= startDate && od.Order.OrderDate <= inclusiveEndDate)
                .GroupBy(od => od.Product.Name)
                .Select(g => new TopProductData
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(od => od.Quantity)
                })
                .OrderByDescending(p => p.QuantitySold)
                .Take(count)
                .ToListAsync();

            return topProducts;
        }

        public async Task<List<RecentOrderData>> GetRecentOrdersAsync(int count)
        {
            var recentOrders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .Select(o => new RecentOrderData
                {
                    OrderId = o.Id,
                    CustomerName = o.User.UserName,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status
                })
                .ToListAsync();

            return recentOrders;
        }
    }
}
