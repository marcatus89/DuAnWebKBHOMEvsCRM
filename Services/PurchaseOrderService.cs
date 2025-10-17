using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoAnTotNghiep.Data;
using DoAnTotNghiep.Models;

namespace DoAnTotNghiep.Services
{
    public class PurchaseOrderService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<PurchaseOrderService> _logger;

        public PurchaseOrderService(ApplicationDbContext dbContext, ILogger<PurchaseOrderService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        /// <summary>
        /// ✅ Tạo mới một phiếu nhập hàng, sinh mã tự động, lưu cả sản phẩm trong đơn.
        /// </summary>
        public async Task CreatePurchaseOrderAsync(PurchaseOrder purchaseOrder)
        {
            if (purchaseOrder == null)
                throw new ArgumentNullException(nameof(purchaseOrder));

            // 🔹 Sinh mã phiếu tự động
            purchaseOrder.PurchaseOrderNumber = await GenerateNextPurchaseOrderNumberAsync();

            purchaseOrder.OrderDate = DateTime.Now;
            purchaseOrder.Status = "Đã đặt hàng";

            // 🔹 Kiểm tra Supplier & Warehouse
            purchaseOrder.Supplier = await _dbContext.Suppliers.FindAsync(purchaseOrder.SupplierId)
                ?? throw new InvalidOperationException($"Không tìm thấy nhà cung cấp ID {purchaseOrder.SupplierId}");

            purchaseOrder.Warehouse = await _dbContext.Warehouses.FindAsync(purchaseOrder.WarehouseId)
                ?? throw new InvalidOperationException($"Không tìm thấy kho ID {purchaseOrder.WarehouseId}");

            // 🔹 Xử lý danh sách sản phẩm
            foreach (var item in purchaseOrder.Items)
            {
                var product = await _dbContext.Products.FindAsync(item.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Sản phẩm ID {item.ProductId} không tồn tại.");

                item.PurchaseOrder = purchaseOrder;
            }

            _dbContext.PurchaseOrders.Add(purchaseOrder);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"✅ Đã tạo đơn nhập hàng: {purchaseOrder.PurchaseOrderNumber}");
        }

        /// <summary>
        /// 🔹 Sinh mã phiếu nhập hàng tự động dạng PN-00001, PN-00002, ...
        /// </summary>
        public async Task<string> GenerateNextPurchaseOrderNumberAsync()
        {
            // Lấy đơn hàng có ID lớn nhất (mới nhất)
            var lastOrder = await _dbContext.PurchaseOrders
                .OrderByDescending(po => po.Id)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastOrder != null)
            {
                // Nếu đã có mã kiểu "PN-00012" thì tách số ra
                var parts = lastOrder.PurchaseOrderNumber.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[1], out int lastNum))
                    nextNumber = lastNum + 1;
            }

            // Format PN-00001
            string newCode = $"PN-{nextNumber:D5}";
            _logger.LogInformation($"🧾 Sinh mã đơn nhập mới: {newCode}");
            return newCode;
        }

        /// <summary>
        /// 🔹 Lấy danh sách tất cả đơn nhập hàng.
        /// </summary>
        public async Task<List<PurchaseOrder>> GetAllAsync()
        {
            return await _dbContext.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Warehouse)
                .Include(po => po.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        /// <summary>
        /// 🔹 Lấy chi tiết một đơn hàng theo ID.
        /// </summary>
        public async Task<PurchaseOrder?> GetByIdAsync(int id)
        {
            return await _dbContext.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Warehouse)
                .Include(po => po.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(po => po.Id == id);
        }

        /// <summary>
        /// 🔹 Cập nhật trạng thái đơn nhập hàng (VD: Đã nhận, Hủy,...)
        /// </summary>
        public async Task UpdateStatusAsync(int id, string newStatus)
        {
            var order = await _dbContext.PurchaseOrders.FindAsync(id);
            if (order == null)
                throw new InvalidOperationException("Không tìm thấy đơn hàng.");

            order.Status = newStatus;
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"🔄 Đã cập nhật trạng thái đơn {order.PurchaseOrderNumber} → {newStatus}");
        }
    }
}
