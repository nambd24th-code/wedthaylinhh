# Kềm Bến Thành – Phiên bản ASP.NET Core MVC (C#)

Đây là bản chuyển đổi từ dự án gốc (React + TypeScript + Express/Node "AI Studio app")
sang **ASP.NET Core 8 MVC** bằng C#, giữ lại toàn bộ nghiệp vụ chính:

- Trang chủ, danh sách sản phẩm, lọc theo danh mục/thương hiệu/giá, tìm kiếm
- Chi tiết sản phẩm: thông số kỹ thuật, hướng dẫn dùng, đánh giá (viết đánh giá mới),
  yêu thích (wishlist), so sánh sản phẩm
- Giỏ hàng (lưu theo Session), áp mã giảm giá, tính phí ship, checkout nhiều
  phương thức thanh toán (COD, chuyển khoản, QR, MoMo, ZaloPay, thẻ)
- Đặt hàng thành công + tra cứu đơn hàng theo mã (VD: `HD8899`)
- Cẩm nang / Blog, Hỏi đáp (FAQ), Liên hệ
- Tài khoản khách hàng (đăng ký/đăng nhập đơn giản, lưu trong bộ nhớ)
- **Trang quản trị (Admin)**: đăng nhập riêng (`admin` / `admin` hoặc `admin` / `kembenthanh2026`),
  quản lý sản phẩm (thêm/sửa/xóa), quản lý đơn hàng (đổi trạng thái), quản lý bài viết,
  cấu hình kịch bản Chatbot AI
- **Trợ lý AI Chatbot** (góc phải màn hình): mặc định trả lời theo bộ quy tắc từ khóa
  tiếng Việt y hệt bản gốc (tư vấn sản phẩm, giá, địa chỉ, bảo hành, ship, tra cứu đơn hàng...).
  Nếu bạn cấu hình `Gemini:ApiKey` trong `appsettings.json`, hệ thống sẽ gọi thẳng
  Gemini REST API (không cần SDK) để trả lời thông minh hơn, và tự động rơi về chế độ
  offline nếu gọi API lỗi.

## Yêu cầu

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) trở lên

## Chạy dự án

```bash
cd KemBenThanhWeb
dotnet restore
dotnet run
```

Sau đó mở trình duyệt tại địa chỉ được in ra (thường là `https://localhost:5001` hoặc
`http://localhost:5000`).

- Trang khách hàng: `/`
- Trang quản trị: `/Admin/Login` (tài khoản demo: `admin` / `admin`)
- Tra cứu đơn hàng mẫu có sẵn: mã `HD8899`

## Cấu hình Chatbot AI (tùy chọn)

Mở `appsettings.json` và điền API Key của Google Gemini:

```json
"Gemini": {
  "ApiKey": "DÁN_API_KEY_CỦA_BẠN_VÀO_ĐÂY",
  "Model": "gemini-2.0-flash"
}
```

Nếu để trống `ApiKey`, chatbot vẫn hoạt động bình thường bằng bộ trả lời mẫu ngoại tuyến
(dò từ khóa tiếng Việt), không cần Internet hay API Key.

## Kiến trúc dự án

```
KemBenThanhWeb/
├── Controllers/         # MVC Controllers (Home, Products, Cart, Orders, Blogs, Account, Admin)
│   └── Api/              # REST API controllers (/api/chat, /api/orders, ...)
├── Models/               # Product, Order, Blog, Faq, Voucher, CartItem, Chat models...
├── Services/
│   ├── DataStore.cs       # "Cơ sở dữ liệu" trong bộ nhớ (thay thế mảng in-memory của Express)
│   ├── ChatBotService.cs  # Logic chatbot (offline keyword-matching + gọi Gemini REST API)
│   └── SessionExtensions.cs
├── Views/                # Razor views (.cshtml) cho từng Controller/Action
└── wwwroot/               # CSS, JS, hình ảnh sản phẩm
```

## Lưu ý khi chuyển đổi

- Dữ liệu (sản phẩm, đơn hàng, blog, tài khoản...) được lưu **trong bộ nhớ (in-memory)**
  giống hệt cơ chế mảng JavaScript của bản gốc — dữ liệu sẽ mất khi restart ứng dụng.
  Muốn lưu trữ lâu dài, bạn có thể thay `DataStore` bằng Entity Framework Core + SQL Server/SQLite
  (cấu trúc Models đã sẵn sàng để ánh xạ sang bảng dữ liệu).
- Giỏ hàng, yêu thích, so sánh sản phẩm, đăng nhập khách hàng/quản trị viên được lưu
  trong **Session** (cookie-based), tương đương state phía client của bản React gốc.
- Giao diện được dựng lại bằng Bootstrap 5 + CSS tùy biến theo tông vàng-đen giống bản gốc,
  không dùng React nữa (dùng Razor Views + vanilla JavaScript cho phần tương tác như giỏ hàng,
  chatbot).
