using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnTotNghiep.Models
{
    public class StockLevel
    {
        public int Id { get; set; }

        // --- Sản phẩm ---
        [Required]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        // --- Vị trí kho ---
        [Required]
        public int LocationId { get; set; }

        [ForeignKey(nameof(LocationId))]
        public virtual Location? Location { get; set; }

        // --- Số lượng ---
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        // --- Liên kết đơn nhập hàng ---
        public int? PurchaseOrderItemId { get; set; }

        [ForeignKey(nameof(PurchaseOrderItemId))]
        public virtual PurchaseOrderItem? PurchaseOrderItem { get; set; }

        // --- Liên kết phiếu chuyển kho ---
        public int? TransferId { get; set; }

        [ForeignKey(nameof(TransferId))]
        public virtual Transfer? Transfer { get; set; }

        // --- Mã phiếu nhập lại (RI1, RI2, ...) ---
        [MaxLength(20)]
        public string? RecallImportNumber { get; set; }
    }
}
