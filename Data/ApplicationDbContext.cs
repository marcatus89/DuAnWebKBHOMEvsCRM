using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DoAnTotNghiep.Models;

namespace DoAnTotNghiep.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // --- DbSets ---
        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = default!;
        public DbSet<Supplier> Suppliers { get; set; } = default!;
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; } = default!;
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; } = default!;
        public DbSet<Shipment> Shipments { get; set; } = default!;
        public DbSet<InventoryLog> InventoryLogs { get; set; } = default!;
        public DbSet<Warehouse> Warehouses { get; set; } = default!;
        public DbSet<Location> Locations { get; set; } = default!;
        public DbSet<StockLevel> StockLevels { get; set; } = default!;
        public DbSet<Transfer> Transfers { get; set; } = default!;
        public DbSet<Ticket> Tickets { get; set; } = default!;
        public DbSet<TicketCategory> TicketCategories { get; set; } = default!;
        public DbSet<TicketComment> TicketComments { get; set; } = default!;
        public DbSet<TicketAttachment> TicketAttachments { get; set; } = default!;
        public DbSet<TicketWatcher> TicketWatchers { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // === STOCK LEVEL RELATIONS ===
            builder.Entity<StockLevel>()
                .HasOne(sl => sl.Product)
                .WithMany(p => p.StockLevels)
                .HasForeignKey(sl => sl.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StockLevel>()
                .HasOne(sl => sl.Location)
                .WithMany()
                .HasForeignKey(sl => sl.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StockLevel>()
                .HasOne(sl => sl.PurchaseOrderItem)
                .WithMany()
                .HasForeignKey(sl => sl.PurchaseOrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StockLevel>()
                .HasOne(sl => sl.Transfer)
                .WithMany()
                .HasForeignKey(sl => sl.TransferId)
                .OnDelete(DeleteBehavior.Restrict);

            // === PURCHASE ORDER ITEM RELATIONS ===
            builder.Entity<PurchaseOrderItem>()
                .HasOne(poi => poi.PurchaseOrder)
                .WithMany(po => po.Items)
                .HasForeignKey(poi => poi.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PurchaseOrderItem>()
                .HasOne(poi => poi.Product)
                .WithMany()
                .HasForeignKey(poi => poi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // === TICKET RELATIONS ===
            builder.Entity<Ticket>()
                .HasOne(t => t.Requester)
                .WithMany()
                .HasForeignKey(t => t.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>()
                .HasOne(t => t.Assignee)
                .WithMany()
                .HasForeignKey(t => t.AssigneeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>()
                .HasOne(t => t.TicketCategory)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.TicketCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // === TICKET COMMENTS ===
            builder.Entity<TicketComment>()
                .HasOne(tc => tc.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TicketId)
                .OnDelete(DeleteBehavior.Cascade); // xóa comment khi xóa ticket

            builder.Entity<TicketComment>()
                .HasOne(tc => tc.Author)
                .WithMany()
                .HasForeignKey(tc => tc.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // === TICKET WATCHERS (no cascade delete) ===
            builder.Entity<TicketWatcher>()
                .HasOne(tw => tw.Ticket)
                .WithMany(t => t.Watchers)
                .HasForeignKey(tw => tw.TicketId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ fix multiple cascade paths

            builder.Entity<TicketWatcher>()
                .HasOne(tw => tw.User)
                .WithMany()
                .HasForeignKey(tw => tw.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // === TICKET ATTACHMENTS ===
            builder.Entity<TicketAttachment>()
                .HasOne(ta => ta.Ticket)
                .WithMany(t => t.Attachments)
                .HasForeignKey(ta => ta.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // === DECIMAL PRECISION ===
            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            builder.Entity<OrderDetail>()
                .Property(d => d.Price)
                .HasPrecision(18, 2);

            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Entity<PurchaseOrderItem>()
                .Property(p => p.UnitPrice)
                .HasPrecision(18, 2);
        }
    }
}
