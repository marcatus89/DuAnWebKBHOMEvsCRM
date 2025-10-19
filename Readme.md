# 🌐 KBHOME: Website Thương mại Điện tử & Hệ thống CRM

## 💡 Giới thiệu dự án

**KBHOME** là đồ án tốt nghiệp, một giải pháp tích hợp toàn diện bao gồm:
1.  **Website Thương mại Điện tử (E-commerce)** chuyên kinh doanh các thiết bị vệ sinh và phòng tắm cao cấp.
2.  **Hệ thống Quản lý Quan hệ Khách hàng (CRM) & Quản lý Quy trình nội bộ** chi tiết (Mua hàng, Kho, Bán hàng, Giao nhận).

Dự án được xây dựng nhằm mô phỏng một quy trình kinh doanh trọn vẹn từ khâu tiếp nhận đơn hàng của khách hàng (E-commerce) đến việc xử lý nghiệp vụ nội bộ (CRM/ERP).

---

## 🛠️ Công nghệ sử dụng (Tech Stack)

Dự án được phát triển trên nền tảng **.NET** với các công nghệ chính:

| Lĩnh vực | Công nghệ/Thư viện | Chi tiết |
| :--- | :--- | :--- |
| **Backend & Frontend** | **Blazor Server** | Nền tảng **.NET** cho cả giao diện và logic. |
| **Cơ sở dữ liệu** | **SQLite** (cho môi trường Dev) | Cơ sở dữ liệu nhẹ, dễ triển khai. |
| **ORM** | **Entity Framework Core** | Quản lý và thao tác với dữ liệu. |
| **Xác thực** | **ASP.NET Core Identity** | Hệ thống Đăng ký, Đăng nhập, và Phân quyền chuyên nghiệp. |
| **Giao diện** | **Bootstrap 5** & **CSS tùy chỉnh** | Thiết kế hiện đại, responsive. |
| **Thư viện phụ** | **NProgress.js** | Hiệu ứng thanh tiến trình tải trang. |

---

## ✨ Các chức năng chính

Dự án được chia thành hai phân hệ lớn: Khách hàng (E-commerce) và Quản trị (CRM).

### 1. Phân hệ Khách hàng (E-commerce)

Được thiết kế với giao diện chuyên nghiệp, hiện đại, và **responsive**, lấy cảm hứng từ kbhome.vn.

* **Trang chủ:** Slider ảnh động, trưng bày danh mục, sản phẩm nổi bật, tin tức, và đối tác.
* **Duyệt sản phẩm:** Xem danh sách (có **phân trang**), **lọc** theo danh mục, và **sắp xếp** theo giá.
* **Tìm kiếm:** Tìm kiếm sản phẩm theo tên.
* **Giỏ hàng & Thanh toán:** Giỏ hàng động, quy trình thanh toán an toàn, và tạo đơn hàng.
* **Quản lý tài khoản:** Đăng ký, đăng nhập, trang cá nhân xem lịch sử đơn hàng.
* **Trải nghiệm người dùng (UX):** Tích hợp hiệu ứng tải trang và thông báo toast hiện đại.

### 2. Phân hệ Quản trị (CRM & Vận hành)

Hệ thống quản lý nội bộ được phân quyền chi tiết theo từng vai trò nghiệp vụ.

#### 📊 Tổng quan & Quản lý Hệ thống (Admin)
* **Dashboard Tổng quan:** Cung cấp cái nhìn tổng quan về doanh thu, số đơn hàng.
* **Quản lý Sản phẩm & Danh mục:** Hỗ trợ đầy đủ chức năng **CRUD** (Create, Read, Update, Delete).
* **Quản lý Người dùng:** Xem danh sách, tạo tài khoản nhân viên mới, và **phân quyền chi tiết** cho từng tài khoản.

#### 🛒 Phân hệ Mua hàng (Purchasing)
* Quản lý Nhà cung cấp (**CRUD**).
* Tạo và Quản lý **Đơn nhập hàng** (với mã phiếu tự động **PN-xxxxx**).

#### 📦 Phân hệ Kho (Warehouse)
* **Dashboard** riêng cho Kho.
* Quy trình **Nhận hàng (Putaway)**: Cập nhật tồn kho tự động.
* Quy trình **Xuất hàng (Picking)**: Chuẩn bị hàng cho đơn của khách.

#### 💰 Phân hệ Kinh doanh (Sales)
* **Dashboard** riêng, chỉ hiển thị các đơn hàng mới cần xác nhận.

#### 🚚 Phân hệ Giao nhận (Logistics)
* **Dashboard** riêng cho Giao nhận.
* Tạo và quản lý **Phiếu giao hàng**, cập nhật mã vận đơn.

---

## 🚀 Hướng dẫn khởi chạy dự án

Để khởi chạy dự án trên máy cục bộ, bạn cần cài đặt **.NET SDK** và sử dụng **Visual Studio Code** hoặc **Visual Studio**.

### Yêu cầu
* **.NET 5.0+ SDK**
* **Visual Studio Code** (hoặc Visual Studio)

### Các bước thực hiện

1.  **Mở dự án:** Mở thư mục dự án bằng Visual Studio Code.
2.  **Khởi chạy:** Mở Terminal và chạy lệnh sau:
    
    dotnet watch
    
3.  **Kết quả:** Ứng dụng sẽ tự động tạo và khởi tạo dữ liệu ban đầu cho database **SQL** khi chạy lần đầu.

---

## 🔑 Tài khoản Demo

Bạn có thể sử dụng các tài khoản sau để trải nghiệm các phân hệ nghiệp vụ khác nhau:

| Vai trò | Email | Mật khẩu | Phân hệ truy cập |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@kbhome.com` | `Password123!` | Toàn quyền (Dashboard, Quản lý Hệ thống) |
| **Sales** | `sales@kbhome.com` | `Password123!` | Bán hàng |
| **Purchasing** | `purchasing@kbhome.com` | `Password123!` | Mua hàng |
| **Warehouse** | `warehouse@kbhome.com` | `Password123!` | Kho |
| **Logistics** | `logistics@kbhome.com` | `Password123!` | Giao nhận |

🗺️ Sơ đồ Logic các Phân hệ Dự án KBHOME
Hệ thống được chia thành 4 luồng logic chính: Bán hàng (E-commerce), Mua hàng (Replenishment), Vận hành (Fulfillment) và Quản trị/Hỗ trợ.

1. Luồng Bán hàng (E-commerce - Khách hàng)
Đây là luồng tương tác trực tiếp của người dùng bên ngoài, tạo ra các đơn hàng cần được xử lý nội bộ.

Duyệt & Tìm kiếm Sản phẩm

Quản lý Giỏ hàng

Thanh toán (Checkout)

Tạo Đơn hàng mới (Trạng thái Pending) → Chuyển cho Phân hệ Kinh doanh

2. Luồng Mua hàng (Purchasing - Tiếp vận Hàng tồn kho)
Đảm bảo nguồn cung ứng hàng hóa và nhập kho.

Quản lý Nhà cung cấp

Tạo Đơn nhập hàng (Purchase Order - PO)

PO Approved → Chuyển cho Phân hệ Kho (Putaway)

3. Luồng Vận hành (Fulfillment - Xử lý Đơn hàng)
Đây là quy trình nghiệp vụ nội bộ xử lý đơn hàng từ lúc tạo đến khi giao cho khách.

3.1. Phân hệ Kinh doanh (Sales)
Nhận Đơn hàng mới (Pending) từ E-commerce.

Kiểm tra và Xác nhận Đơn hàng (Confirmed).

Đơn hàng Confirmed → Chuyển cho Phân hệ Kho (Picking).

3.2. Phân hệ Kho (Warehouse)
Quản lý hàng tồn kho, vị trí và các nghiệp vụ nhập/xuất kho.

Nhận hàng (Putaway): Nhận hàng từ PO, cập nhật tồn kho theo vị trí.

Xuất hàng (Picking): Chuẩn bị hàng cho đơn hàng đã được Sales xác nhận.

Hàng đã Pick → Chuyển cho Phân hệ Giao nhận.

3.3. Phân hệ Giao nhận (Logistics)
Tạo Phiếu giao hàng (Shipment) cho đơn hàng đã được Kho chuẩn bị.

Cập nhật mã vận đơn và trạng thái giao hàng.

Giao hàng thành công → Cập nhật trạng thái Order (Completed).

4. Luồng Quản trị & Hỗ trợ (Admin & Helpdesk)
Các chức năng quản lý tổng thể hệ thống và hỗ trợ khách hàng.

Dashboard Tổng quan: Theo dõi chỉ số doanh thu, đơn hàng.

Quản lý Hệ thống (Admin):

CRUD Danh mục & Sản phẩm.

Quản lý Người dùng & Phân quyền.

Hệ thống Ticket/Helpdesk:

Khách hàng tạo Ticket.

Admin/Nhân viên quản lý và phản hồi Ticket.

