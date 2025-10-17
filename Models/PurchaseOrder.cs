using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnTotNghiep.Models
{
    public class PurchaseOrder
    {
        public int Id { get; set; }

        
        public string PurchaseOrderNumber { get; set; } = string.Empty;

        // 🔹 Nhà cung cấp
        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp.")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhà cung cấp hợp lệ.")]
        [ForeignKey(nameof(Supplier))]
        public int SupplierId { get; set; }
        public virtual Supplier? Supplier { get; set; }

        // 🔹 Kho đích
        [Required(ErrorMessage = "Vui lòng chọn kho nhận hàng.")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn kho nhận hàng hợp lệ.")]
        [ForeignKey(nameof(Warehouse))]
        public int WarehouseId { get; set; }
        public virtual Warehouse? Warehouse { get; set; }

        // 🔹 Thông tin khác
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string Status { get; set; } = "Đã đặt hàng";

        // 🔹 Danh sách sản phẩm trong đơn
        public virtual ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    }
}
