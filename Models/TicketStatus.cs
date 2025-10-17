namespace DoAnTotNghiep.Models // Đảm bảo namespace này khớp với các model khác của bạn
{
    public enum TicketStatus
    {
        // Bạn có thể tùy chỉnh các giá trị này theo nhu cầu
        Open,        // 0: Mới tạo, chưa có ai xử lý
        InProgress,  // 1: Đang trong quá trình xử lý
        Resolved,    // 2: Đã giải quyết xong
        Closed       // 3: Đã đóng hoàn toàn
    }
}