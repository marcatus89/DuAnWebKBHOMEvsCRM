using System;
using System.Linq;
using System.Threading.Tasks;
using DoAnTotNghiep.Data;
using DoAnTotNghiep.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Data;

namespace DoAnTotNghiep.Services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CartService _cartService;
        private readonly ILogger<OrderService> _logger;

        public OrderService(ApplicationDbContext dbContext, CartService cartService, ILogger<OrderService> logger)
        {
            _dbContext = dbContext;
            _cartService = cartService;
            _logger = logger;
        }

        public async Task<(bool Success, string ErrorMessage)> PlaceOrderAsync(Order order, ClaimsPrincipal user)
        {
            var cartItems = _cartService.Items;
            if (!cartItems.Any()) return (false, "Giỏ hàng của bạn đang trống.");

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                order.OrderDate = DateTime.Now;
                order.TotalAmount = _cartService.Total;
                order.Status = "Chờ xác nhận";
                order.UserId = userId;

                foreach (var item in cartItems)
                {
                    var physicalStock = await _dbContext.StockLevels
                        .Where(sl => sl.ProductId == item.ProductId)
                        .SumAsync(sl => sl.Quantity);

                    var allocatedStock = await _dbContext.OrderDetails
                        .Include(od => od.Order)
                        .Where(od => od.ProductId == item.ProductId &&
                                     (od.Order.Status == "Chờ xác nhận" ||
                                      od.Order.Status == "Chờ thanh toán" ||
                                      od.Order.Status == "Đã thanh toán"))
                        .SumAsync(od => od.Quantity);
                    
                    var availableStock = physicalStock - allocatedStock;

                    if (availableStock < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Xin lỗi, sản phẩm '{item.ProductName}' không đủ số lượng để đặt (chỉ còn {availableStock} sản phẩm khả dụng).");
                    }

                    var orderDetail = new OrderDetail
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName ?? string.Empty,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    order.OrderDetails.Add(orderDetail);
                }
                
                await _dbContext.Orders.AddAsync(order);
                await _dbContext.SaveChangesAsync();
                
                await transaction.CommitAsync();

                _cartService.ClearCart();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lưu đơn hàng, giao dịch đã được rollback.");
                await transaction.RollbackAsync();
                return (false, "Đã có lỗi xảy ra khi lưu đơn hàng. Vui lòng thử lại.");
            }
        }

        public async Task<List<Order>> GetOrdersByStatusAsync(string status)
        {
            return await _dbContext.Orders
                                 .Where(o => o.Status == status)
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }

        public async Task<bool> ConfirmRecallAsync(int orderId)
        {
            var order = await _dbContext.Orders.FindAsync(orderId);
            if (order == null || order.Status != "Yêu cầu thu hồi")
            {
                _logger.LogWarning($"Không thể xác nhận thu hồi cho đơn hàng {orderId}. Trạng thái hiện tại: {order?.Status}");
                return false;
            }

            order.Status = "Đã xác nhận thu hồi";
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CompleteRecallPutawayAsync(int orderId, string userId)
        {
            var order = await _dbContext.Orders
                                      .Include(o => o.OrderDetails)
                                      .ThenInclude(od => od.Product)
                                      .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null || order.Status != "Đã xác nhận thu hồi")
            {
                _logger.LogWarning($"Không thể hoàn tất putaway cho đơn hàng {orderId}. Trạng thái hiện tại: {order?.Status}");
                return false;
            }

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var currentUser = await _dbContext.Users.FindAsync(userId);
                if (currentUser == null)
                {
                    throw new Exception($"Không tìm thấy người dùng với ID: {userId}");
                }

                foreach (var item in order.OrderDetails)
                {
                    // ⚠️ SỬA LỖI: Sử dụng thuộc tính 'Code' của Location
                    var recallLocation = await _dbContext.Locations.FirstOrDefaultAsync(l => l.Code == "RECALL");
                    if (recallLocation == null)
                    {
                        _logger.LogError("Không tìm thấy vị trí kho có Code = 'RECALL'. Vui lòng tạo vị trí này.");
                        throw new Exception("Không tìm thấy vị trí RECALL.");
                    }
                    
                    var stockLevel = await _dbContext.StockLevels
                        .FirstOrDefaultAsync(s => s.ProductId == item.ProductId && s.LocationId == recallLocation.Id);
                    
                    // Lấy số lượng tồn kho cũ trước khi thay đổi
                    var oldQuantity = await _dbContext.StockLevels.Where(s => s.ProductId == item.ProductId).SumAsync(s => s.Quantity);

                    if (stockLevel == null)
                    {
                        stockLevel = new StockLevel
                        {
                            ProductId = item.ProductId,
                            LocationId = recallLocation.Id,
                            Quantity = item.Quantity
                        };
                        _dbContext.StockLevels.Add(stockLevel);
                    }
                    else
                    {
                        stockLevel.Quantity += item.Quantity;
                    }

                    // ⚠️ SỬA LỖI: Sử dụng đúng thuộc tính từ model InventoryLog.cs
                    var inventoryLog = new InventoryLog
                    {
                        ProductId = item.ProductId,
                        QuantityChange = item.Quantity,
                        OldQuantity = oldQuantity,
                        NewQuantity = oldQuantity + item.Quantity,
                        Reason = $"Nhập lại hàng thu hồi từ đơn hàng #{order.Id}",
                        UserEmail = currentUser.Email, // Gán email của người dùng
                        Timestamp = DateTime.Now
                    };
                    _dbContext.InventoryLogs.Add(inventoryLog);
                }

                order.Status = "Đã hủy";

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi xử lý putaway cho đơn hàng thu hồi {orderId}. Giao dịch đã được rollback.");
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}