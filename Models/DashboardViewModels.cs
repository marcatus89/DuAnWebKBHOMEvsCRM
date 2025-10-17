using System.Collections.Generic;
namespace DoAnTotNghiep.Services
{
    // Dữ liệu thống kê tổng quan
    public class DashboardStats
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int NewCustomers { get; set; }
        public int CancelledOrdersThisMonth { get; set; }
        public decimal CancelledOrdersValueThisMonth { get; set; }
    }

    // Dữ liệu cho biểu đồ doanh thu
    public class RevenueChartData
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> Data { get; set; } = new();
    }

    // Dữ liệu cho các sản phẩm bán chạy
    public class TopProductData
    {
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
    }

    // Dữ liệu cho đơn hàng gần đây
    public class RecentOrderData
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    // Model tổng hợp cho toàn bộ Dashboard
    public class DashboardViewModel
    {
        public DashboardStats? Stats { get; set; }
        public RevenueChartData? RevenueByMonth { get; set; }
        public List<TopProductData> TopSellingProducts { get; set; } = new();
        public List<RecentOrderData> RecentOrders { get; set; } = new();
    }
}