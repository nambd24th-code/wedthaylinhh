using KemBenThanhWeb.Models;

namespace KemBenThanhWeb.Data;

/// <summary>
/// Seeds the database with the original demo data (products, blogs, faqs, vouchers, a sample order)
/// the very first time the app connects to an empty database. Safe to call on every startup —
/// it checks Any() first so it never duplicates rows.
/// </summary>
public static class DbSeeder
{
    public static void SeedIfEmpty(AppDbContext db)
    {
        if (!db.Products.Any())
        {
            db.Products.AddRange(SeedProducts());
        }

        if (!db.Blogs.Any())
        {
            db.Blogs.AddRange(SeedBlogs());
        }

        if (!db.Faqs.Any())
        {
            db.Faqs.AddRange(SeedFaqs());
        }

        if (!db.Vouchers.Any())
        {
            db.Vouchers.AddRange(SeedVouchers());
        }

        if (!db.Orders.Any())
        {
            db.Orders.AddRange(SeedOrders());
        }

        db.SaveChanges();
    }

    private static List<Order> SeedOrders() => new()
    {
        new Order
        {
            Id = "HD8899",
            CustomerName = "Nguyễn Văn Nam",
            Phone = "0916188818",
            Email = "quocnam1962006@gmail.com",
            Address = "740 QL1A, Long An, Tây Ninh, Việt Nam",
            Items = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductId = "prod-1",
                    ProductName = "Kềm cắt móng KM-506",
                    ProductCode = "KM-506",
                    Price = 150000,
                    Quantity = 1,
                    Image = "/images/kem_km506_1782618608126.jpg"
                }
            },
            Subtotal = 150000,
            Discount = 0,
            ShippingFee = 30000,
            Total = 180000,
            PaymentMethod = "COD",
            Status = "delivering",
            Date = "2026-06-27"
        }
    };

    private static List<Voucher> SeedVouchers() => new()
    {
        new Voucher { Code = "BENTHANH10", Discount = 10, Type = "percent", MinOrder = 200000, Desc = "Giảm 10% cho đơn từ 200k" },
        new Voucher { Code = "BENTHANHFREE", Discount = 30000, Type = "amount", MinOrder = 300000, Desc = "Miễn phí vận chuyển đơn từ 300k" }
    };

    private static List<Faq> SeedFaqs() => new()
    {
        new Faq { Id = "faq-1", Question = "Sản phẩm kềm nào tốt nhất cho việc cắt móng dày cứng?",
            Answer = "Dòng kềm cắt móng KM-501 mạ vàng cao cấp hoặc kềm KM-506 với lưỡi cắt đầm chắc, mũi rộng và lực cắt tối ưu là giải pháp hoàn hảo để xử lý các bộ móng chân dày cứng một cách êm ái nhất." },
        new Faq { Id = "faq-2", Question = "Nên dùng loại kềm nào để cắt da thừa, lấy khóe móng?",
            Answer = "Bạn nên chọn dòng Kềm cắt da KD-501 mạ vàng hoặc KD-06. Hai dòng này có lưỡi mỏng tinh tế, mũi kềm nhỏ gọn lách sâu vào da chết cực ngọt, không gây trầy xước đau rát khóe da." },
        new Faq { Id = "faq-3", Question = "Cửa hàng Kềm Bến Thành nằm ở đâu?",
            Answer = "Cửa hàng chính thức của Kềm Bến Thành tọa lạc tại địa chỉ: 740 QL1A, Long An, Tây Ninh, Việt Nam. Quý khách có thể ghé trực tiếp trải nghiệm thử kềm hoặc đặt giao hàng hỏa tốc." },
        new Faq { Id = "faq-4", Question = "Kềm Bến Thành có giao hàng toàn quốc (ship COD) không?",
            Answer = "Có, chúng tôi giao hàng tận nơi trên toàn quốc (63 tỉnh thành). Quý khách nhận kềm được đồng kiểm tra thử độ sắc bén, cốt êm trước khi thanh toán. Miễn phí vận chuyển cho đơn hàng từ 300.000đ trở lên!" }
    };

    private static List<Blog> SeedBlogs() => new()
    {
        new Blog
        {
            Id = "blog-1",
            Title = "Cách chọn kềm cắt móng chuyên nghiệp cho thợ mới bắt đầu",
            Summary = "Làm thế nào để chọn được một cây kềm vừa vặn, bén ngọt, bền bỉ mà không làm mỏi cổ tay khi thao tác hàng giờ liền? Hãy cùng Kềm Bến Thành xem ngay 5 tiêu chí vàng sau đây.",
            Content = "Việc lựa chọn một cây kềm cắt móng hay kềm cắt da phù hợp chính là \"vũ khí\" quyết định chất lượng dịch vụ của một thợ làm nail. Dưới đây là những chia sẻ chi tiết từ Kềm Bến Thành để giúp các bạn mới vào nghề lựa chọn đúng chiếc kềm ưng ý nhất:\n\n" +
                "1. Chất liệu thép (Thép thường, Inox hay Cobalt?):\n" +
                "   - Thép Carbon thường: Dễ gỉ sét nếu dính nước, nhưng lưỡi cắt mài lại rất sắc bén và giá thành rẻ.\n" +
                "   - Thép Inox không gỉ (Stainless Steel - SUS304/420): Chống gỉ tốt, tiệt trùng lò hấp thoải mái, cực bền như trên cây kềm KM-506.\n" +
                "   - Thép Carbon siêu cứng mạ vàng: Độ cứng tối ưu, lưỡi cắt bền bỉ cực lâu như dòng kềm KD-501 mạ vàng cao cấp.\n\n" +
                "2. Kích thước lưỡi kềm (Mũi kềm):\n" +
                "   - Mũi 14 (5.5mm): Thích hợp cắt da những góc nhỏ hẹp, lách da khóe móng chuẩn xác. Như dòng kềm KD-06.\n" +
                "   - Mũi 16 (6.5mm): Bản lưỡi rộng, cắt nhanh hơn ở các diện tích móng dày, điển hình như KM-506.\n\n" +
                "3. Kiểm tra độ bén ngọt của kềm:\n" +
                "   - Đặt nhẹ lưỡi kềm lên một miếng nilon mỏng và bóp nhẹ, nếu vết đứt phẳng lỳ không có xơ nilon chứng tỏ kềm cực kỳ bén khít.",
            Image = "/images/kem_km501_1782618622726.jpg",
            Author = "Kềm Bến Thành - Tư vấn viên",
            Date = "2026-06-25",
            Slug = "cach-chon-kem-cat-mong-chuyen-nghiep",
            Views = 1250
        },
        new Blog
        {
            Id = "blog-2",
            Title = "Tại sao kềm mạ vàng Kềm Bến Thành lại được các Salon ưa chuộng?",
            Summary = "Nước mạ vàng sang trọng cùng chất liệu thép được tôi luyện gia cường giúp các sản phẩm kềm KM-501 và KD-501 khẳng định đẳng cấp chuyên nghiệp.",
            Content = "Các salon nail cao cấp không chỉ quan tâm đến độ bén mà còn cực kỳ chú ý đến hình ảnh chuyên nghiệp trong mắt khách hàng.\n\n" +
                "Vì sao dòng kềm mạ vàng KM-501 và KD-501 của Kềm Bến Thành lại dẫn đầu xu hướng?\n\n" +
                "- Hợp kim gia cường chịu lực: Được luyện từ dòng thép carbon chất lượng kết hợp mạ vàng nano, mang tới tính thẩm mỹ vượt trội, chống xỉn màu hiệu quả khi hấp khử trùng liên tục.\n" +
                "- Sự hoàn thiện thủ công: Mỗi sản phẩm được mài dũa dưới kính hiển vi bởi các nghệ nhân rèn cốt cán của Kềm Bến Thành, đảm bảo độ êm dịu cực đỉnh của cốt trục, không gây rung lắc hay rít kẹt khi làm da cho khách.",
            Image = "/images/kem_kd501_1782618650453.jpg",
            Author = "Kềm Bến Thành - Kỹ thuật viên",
            Date = "2026-06-26",
            Slug = "kem-ma-vang-ben-thanh",
            Views = 890
        }
    };

    private static List<Product> SeedProducts() => new()
    {
        new Product
        {
            Id = "prod-1", Code = "KM-506", Name = "Kềm cắt móng KM-506",
            Category = "Kềm cắt móng", Brand = "Kềm Bến Thành",
            Price = 150000, OriginalPrice = 195000, Stock = 50,
            Images = new() { "/images/kem_km506_1782618608126.jpg" },
            VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
            Rating = 4.8,
            Description = "Kềm cắt móng chuyên nghiệp KM-506 được chế tác tỉ mỉ từ thép không gỉ cao cấp sáng bóng. Lưỡi cắt mài bén thủ công cực tinh xảo, cốt kềm siêu êm lách mượt giúp tạo đường cắt chuẩn xác tuyệt đối mà không cần dùng nhiều lực.",
            Specifications = new Specifications
            {
                Material = "Thép không gỉ cao cấp (Inox cao cấp)",
                Sharpness = "Bén ngọt vượt trội, mài tay tinh xảo bởi nghệ nhân lành nghề",
                Origin = "Kềm Bến Thành - Việt Nam",
                Warranty = "12 tháng chính hãng (Hỗ trợ đổi mới cốt kềm trong 7 ngày)",
                Size = "Dài 11.2 cm, Rộng 4.8 cm",
                JawSize = "Mũi 16 (6.5mm)"
            },
            UsageGuide = "Sử dụng chuyên để cắt tỉa móng tay, móng chân dày gọn gàng. Sau khi dùng, lau sạch bụi bẩn bằng cồn sát khuẩn, bôi mỡ cốt kềm định kỳ và bảo quản nơi khô ráo thoáng mát.",
            Reviews = new List<Review>
            {
                new Review { Id = "rev-1", ProductId = "prod-1", UserName = "Hồng Hạnh (Nail Salon)",
                    UserAvatar = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?auto=format&fit=crop&q=80&w=150",
                    Rating = 5, Comment = "Kềm KM-506 bén vô cùng, cốt chạy cực kỳ mượt và êm ái. Rất thích hợp làm dịch vụ.",
                    Date = "2026-06-25", Approved = true }
            },
            IsBestSeller = true, IsNew = true
        },
        new Product
        {
            Id = "prod-2", Code = "KM-501", Name = "Kềm cắt móng KM-501",
            Category = "Kềm cắt móng", Brand = "Kềm Bến Thành",
            Price = 180000, OriginalPrice = 240000, Stock = 45,
            Images = new() { "/images/kem_km501_1782618622726.jpg" },
            VideoUrl = "https://www.w3schools.com/html/movie.mp4",
            Rating = 4.9,
            Description = "Phiên bản Kềm cắt móng KM-501 cao cấp sở hữu nước mạ vàng sang trọng cùng chất liệu thép tôi đặc biệt chống mài mòn cao. Thiết kế công thái học hoàn mĩ giúp người thợ nail thao tác dễ dàng mà không mỏi tay.",
            Specifications = new Specifications
            {
                Material = "Hợp kim thép tôi luyện phủ mạ vàng gold cao cấp",
                Sharpness = "Lưỡi cắt khít hoàn hảo từ mũi tới gót, sắc bén lâu dài",
                Origin = "Kềm Bến Thành - Việt Nam",
                Warranty = "18 tháng bảo hành kỹ thuật chính hãng",
                Size = "Dài 11.4 cm, Rộng 5.0 cm",
                JawSize = "Mũi 14 (5.5mm)"
            },
            UsageGuide = "Dành cho thợ nail chuyên nghiệp cắt tỉa móng dứt khoát. Tránh rơi kềm hoặc tác động lực mạnh vào bề mặt gạch đá gây mẻ lưỡi.",
            Reviews = new List<Review>
            {
                new Review { Id = "rev-2", ProductId = "prod-2", UserName = "Lê Thảo Vy",
                    UserAvatar = "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?auto=format&fit=crop&q=80&w=150",
                    Rating = 5, Comment = "Nhìn bên ngoài siêu sang xịn luôn ạ. Lưỡi kềm bén ngọt lách móng cực chuẩn.",
                    Date = "2026-06-26", Approved = true }
            },
            IsBestSeller = true, IsNew = false
        },
        new Product
        {
            Id = "prod-3", Code = "KD-06", Name = "Kềm cắt da KD-06",
            Category = "Kềm cắt da", Brand = "Kềm Bến Thành",
            Price = 160000, OriginalPrice = 210000, Stock = 35,
            Images = new() { "/images/kem_kd06_1782618637192.jpg" },
            Rating = 4.7,
            Description = "Dòng Kềm cắt da KD-06 huyền thoại chuyên dụng cho thao tác lấy khóe móng và cắt bỏ biểu bì thừa quanh móng tay móng chân. Lưỡi kềm siêu mảnh và sắc sảo, giúp thợ nail đi sâu lách khóe êm ái không đau rát.",
            Specifications = new Specifications
            {
                Material = "Thép không gỉ Inox chất lượng cao chuyên nghiệp",
                Sharpness = "Công nghệ mài mâm CNC siêu mỏng cực sắc bén",
                Origin = "Kềm Bến Thành - Việt Nam",
                Warranty = "12 tháng chống rỉ sét chính hãng",
                Size = "Dài 11.0 cm, Rộng 4.7 cm",
                JawSize = "Mũi 14 (5.5mm)"
            },
            UsageGuide = "Sử dụng để làm sạch da quanh viền móng. Nên ngâm tay chân trong nước ấm làm mềm da trước khi cắt da thừa.",
            Reviews = new List<Review>
            {
                new Review { Id = "rev-3", ProductId = "prod-3", UserName = "Minh Thư (Nail Artist)",
                    UserAvatar = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&q=80&w=150",
                    Rating = 5, Comment = "Bén lắm nha, đi khóe sâu cực ngọt, lưỡi mảnh vừa vặn dễ nhặt da chết cực kỳ.",
                    Date = "2026-06-24", Approved = true }
            },
            IsBestSeller = false, IsNew = true
        },
        new Product
        {
            Id = "prod-4", Code = "KD-501", Name = "Kềm cắt da KD-501",
            Category = "Kềm cắt da", Brand = "Kềm Bến Thành",
            Price = 190000, OriginalPrice = 260000, Stock = 40,
            Images = new() { "/images/kem_kd501_1782618650453.jpg" },
            Rating = 5.0,
            Description = "Siêu phẩm Kềm cắt da KD-501 mạ vàng hoàng gia cao cấp. Lực cắt vô cùng nhẹ nhàng, cốt phẳng chạy êm trợ lực tuyệt hảo. Lưỡi kềm được chế tạo tinh xảo đạt độ bền sắc bén dài lâu lý tưởng cho các salon sang trọng bậc nhất.",
            Specifications = new Specifications
            {
                Material = "Thép carbon siêu cứng phủ mạ vàng cao cấp chống xỉn màu",
                Sharpness = "Bén ngọt vĩnh viễn, mài lưỡi vi điểm CNC chính xác",
                Origin = "Kềm Bến Thành - Việt Nam",
                Warranty = "24 tháng bảo hành kỹ thuật vàng",
                Size = "Dài 11.1 cm, Rộng 4.8 cm",
                JawSize = "Mũi 12 (4.5mm) siêu mảnh lấy khóe"
            },
            UsageGuide = "Sử dụng để tỉa da khóe chuyên sâu. Lau sạch và bôi dầu bảo quản cốt sau mỗi lần tiệt trùng nhiệt độ cao.",
            Reviews = new List<Review>
            {
                new Review { Id = "rev-4", ProductId = "prod-4", UserName = "Mỹ Linh",
                    UserAvatar = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&q=80&w=150",
                    Rating = 5, Comment = "Đỉnh cao kềm cắt da! Vừa bén vừa sang chảnh, cầm lên tay là thích liền, làm cho khách rất an tâm.",
                    Date = "2026-06-27", Approved = true }
            },
            IsBestSeller = true, IsNew = false
        }
    };
}
