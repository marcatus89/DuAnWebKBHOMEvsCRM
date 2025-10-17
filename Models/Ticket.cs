using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace DoAnTotNghiep.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung mô tả.")]
        public string Description { get; set; } = string.Empty;

        // 🔹 Trạng thái ticket (Open, InProgress, Closed, v.v.)
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        // 🔹 Mức độ ưu tiên (Low, Normal, High, Urgent)
        public TicketPriority Priority { get; set; } = TicketPriority.Normal;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime LastUpdatedAt { get; set; } = DateTime.Now;

        // 🔹 Người tạo yêu cầu (Requestor)
        
        public string RequesterId { get; set; } = string.Empty;

        [ForeignKey(nameof(RequesterId))]
        public virtual IdentityUser? Requester { get; set; }

        // 🔹 Người được gán xử lý ticket
        public string? AssigneeId { get; set; }

        [ForeignKey(nameof(AssigneeId))]
        public virtual IdentityUser? Assignee { get; set; }

        // 🔹 Danh mục ticket (nếu có)
        public int? TicketCategoryId { get; set; }

        [ForeignKey(nameof(TicketCategoryId))]
        public virtual TicketCategory? TicketCategory { get; set; }

        // 🔹 Danh sách bình luận
        public virtual ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();

        // 🔹 Danh sách file đính kèm
        public virtual ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();

        // 🔹 Danh sách người theo dõi (watchers)
        public virtual ICollection<TicketWatcher> Watchers { get; set; } = new List<TicketWatcher>();

        // 🔹 Thuộc tính tạm (không lưu DB) — xác định ticket đã đọc hay chưa
        [NotMapped]
        public bool IsRead { get; set; } = true;
    }
}