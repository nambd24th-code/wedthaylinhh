using System.Text;
using System.Text.Json;
using KemBenThanhWeb.Models;

namespace KemBenThanhWeb.Services;

/// <summary>
/// Ported from the original server.ts generateOfflineResponse() + /api/chat route.
/// Uses simple Vietnamese keyword matching when no Gemini API key is configured,
/// and calls the Gemini REST API directly (no SDK needed) when a key is present.
/// </summary>
public class ChatBotService
{
    private readonly DataStore _store;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public ChatBotService(DataStore store, IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _store = store;
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public async Task<string> GetReplyAsync(string message, List<ChatHistoryItem>? history)
    {
        var apiKey = _config["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return GenerateOfflineResponse(message);
        }

        try
        {
            return await CallGeminiAsync(message, history!, apiKey);
        }
        catch
        {
            // Graceful fallback to offline keyword matching if the live Gemini call fails
            return GenerateOfflineResponse(message);
        }
    }

    private async Task<string> CallGeminiAsync(string message, List<ChatHistoryItem> history, string apiKey)
    {
        var model = _config["Gemini:Model"] ?? "gemini-2.0-flash";
        var client = _httpClientFactory.CreateClient();

        var productsInfo = _store.Products.Select(p => new
        {
            id = p.Id,
            code = p.Code,
            name = p.Name,
            category = p.Category,
            brand = p.Brand,
            price = p.Price,
            originalPrice = p.OriginalPrice,
            stock = p.Stock,
            rating = p.Rating,
            description = p.Description,
            material = p.Specifications.Material,
            sharpness = p.Specifications.Sharpness,
            origin = p.Specifications.Origin,
            warranty = p.Specifications.Warranty,
            jawSize = p.Specifications.JawSize
        });

        var systemInstruction =
            "Bạn là chuyên gia tư vấn bán hàng 24/7 của thương hiệu \"Kềm Bến Thành\" - địa chỉ uy tín tại: 740 QL1A, Long An, Tây Ninh, Việt Nam. " +
            "Phân phối sỉ lẻ kềm cắt móng, kềm cắt da cao cấp sản xuất tinh hoa nghệ nhân Việt.\n\n" +
            "Nhiệm vụ của bạn:\n" +
            "1. Chào đón khách hàng niềm nở, thân thiện, lịch sự và chuyên nghiệp dưới thương hiệu Kềm Bến Thành.\n" +
            "2. Trả lời các câu hỏi về sản phẩm dựa trên thông tin chính xác được cung cấp dưới đây.\n" +
            "3. Tư vấn chọn loại kềm phù hợp theo nhu cầu (cắt da, cắt móng, móng dày móng mỏng, mạ vàng gold sang trọng, chất liệu thép inox chống gỉ...).\n" +
            "4. Địa chỉ chính thức: 740 QL1A, Long An, Tây Ninh, Việt Nam. Số điện thoại: 0916 18 88 18 - 0902 62 62 92.\n" +
            "5. Hỗ trợ tra cứu thông tin đơn hàng nếu khách hỏi. (Mã đơn hàng có dạng HD8899).\n" +
            "6. Giải đáp thắc mắc về chính sách bảo hành, giao hàng toàn quốc (đồng giá 30k, miễn phí ship đơn từ 300k).\n\n" +
            $"Danh sách đơn hàng hiện có để tra cứu:\n{JsonSerializer.Serialize(_store.Orders)}\n\n" +
            $"Thông tin Sản phẩm tại shop (Chỉ có duy nhất 4 sản phẩm này):\n{JsonSerializer.Serialize(productsInfo)}\n\n" +
            $"Dữ liệu huấn luyện bổ sung từ quản trị viên:\n{_store.ChatbotRules}\n\n" +
            "Lưu ý quan trọng:\n" +
            "- Luôn trả lời bằng Tiếng Việt thân thiện, nhiệt tình, xưng hô \"dạ\" lễ phép.\n" +
            "- Không bịa đặt thông tin sản phẩm không có trong danh sách.\n" +
            "- Gợi ý mã sản phẩm cụ thể (KM-506, KM-501, KD-06, KD-501) khi tư vấn.\n" +
            "- Định dạng câu trả lời đẹp mắt bằng Markdown, xuống dòng rõ ràng, bôi đậm từ khóa quan trọng.";

        var contents = new List<object>();
        if (history != null)
        {
            foreach (var h in history)
            {
                contents.Add(new { role = h.Role, parts = new[] { new { text = h.Text } } });
            }
        }
        contents.Add(new { role = "user", parts = new[] { new { text = message } } });

        var payload = new
        {
            contents,
            systemInstruction = new { parts = new[] { new { text = systemInstruction } } },
            generationConfig = new { temperature = 0.7 }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
        var json = JsonSerializer.Serialize(payload);
        using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(url, httpContent);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(body);

        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return string.IsNullOrWhiteSpace(text) ? GenerateOfflineResponse(message) : text;
    }

    public string GenerateOfflineResponse(string message)
    {
        var msg = message.ToLowerInvariant();

        if (Any(msg, "tốt nhất", "loại nào tốt", "khuyên dùng", "recommend", "recommed"))
        {
            return "Dạ, để trả lời câu hỏi của anh/chị, dòng sản phẩm tốt nhất và được ưa chuộng hàng đầu của **Kềm Bến Thành** là:\n" +
                "- **Kềm Cắt Da Cao Cấp KD-501** (Giá: **190.000đ**): Sở hữu lớp mạ vàng hoàng gia 24k siêu sang, cốt kềm êm phẳng lỳ trợ lực tốt và lưỡi cắt mài vi điểm CNC siêu bén, chuyên nhặt da thừa sạch sẽ, lách khóe êm ái không đau rát.\n" +
                "- **Kềm Cắt Móng Chuyên Nghiệp KM-501** (Giá: **180.000đ**): Luyện từ hợp kim thép tôi đặc biệt chống mài mòn, mạ vàng sang trọng, chuyên trị các loại móng tay móng chân dày cứng một cách ngọt ngào nhất.\n\n" +
                "Quý khách mua đơn từ 300.000đ được **miễn phí giao hàng toàn quốc**, nhận hàng được thử kềm bén ngọt mới thanh toán ạ!";
        }

        if (Any(msg, "cắt da", "da thừa", "khóe", "kd06", "kd501", "kd-06", "kd-501", "nhặt da", "lấy khóe"))
        {
            return "Dạ, đối với nhu cầu **cắt tỉa da thừa và lấy khóe móng**, Kềm Bến Thành có 2 dòng sản phẩm chuyên dụng xuất sắc:\n" +
                "1. **Kềm Cắt Da KD-06** (Giá: **160.000đ**): Chế tác từ thép không gỉ Inox cao cấp, công nghệ mài mâm CNC siêu mỏng cực bén giúp đi sâu lách khóe êm ái, rất hợp thợ nail/salon.\n" +
                "2. **Kềm Cắt Da Cao Cấp KD-501** (Giá: **190.000đ**): Bản mạ vàng hoàng gia chống xỉn màu cực tốt, lực cắt vô cùng nhẹ nhàng, cốt phẳng chạy êm trợ lực tuyệt hảo. Lưỡi kềm siêu mảnh lấy khóe vi điểm cực sạch.\n\n" +
                "Anh/chị muốn đặt mẫu nào để shop đóng gói giao hỏa tốc hoặc gửi tư vấn thêm ạ?";
        }

        if (Any(msg, "cắt móng", "móng dày", "móng chân", "km506", "km501", "km-506", "km-501", "cắt móng dày"))
        {
            return "Dạ, đối với nhu cầu **cắt tỉa móng tay, móng chân dày gọn gàng**, Kềm Bến Thành có 2 dòng sản phẩm lực cắt cực đầm và bén:\n" +
                "1. **Kềm Cắt Móng KM-506** (Giá: **150.000đ**): Chế tác từ thép không gỉ sáng bóng, lưỡi kềm được mài tay thủ công bởi nghệ nhân tay nghề cao, cốt kềm lách mượt cắt dứt khoát không xơ móng.\n" +
                "2. **Kềm Cắt Móng Cao Cấp KM-501** (Giá: **180.000đ**): Nước mạ vàng sang trọng cùng chất liệu thép tôi đặc biệt chống mài mòn cao, thiết kế công thái học hoàn mĩ giúp người thợ thao tác cả ngày không mỏi tay.\n\n" +
                "Cả 2 dòng đều cực kỳ bén ngọt, anh/chị chọn dòng mạ vàng sang chảnh hay dòng inox sáng bóng ạ?";
        }

        if (Any(msg, "giá bao nhiêu", "bao nhiêu tiền", "báo giá", "giá cả", "bảng giá", "nhiêu một", "báo giá kềm"))
        {
            return "Dạ, Kềm Bến Thành xin gửi bảng báo giá xưởng chính thức cho 4 sản phẩm chính:\n" +
                "1. **Kềm cắt móng KM-506**: **150.000đ** (Thép inox sáng bóng)\n" +
                "2. **Kềm cắt móng KM-501**: **180.000đ** (Mạ vàng cao cấp, chống mài mòn)\n" +
                "3. **Kềm cắt da KD-06**: **160.000đ** (Thép inox nhặt da lách khóe)\n" +
                "4. **Kềm cắt da KD-501**: **190.000đ** (Mạ vàng hoàng gia nhặt da siêu mịn)\n\n" +
                "🎁 **Ưu đãi cực lớn hôm nay**:\n" +
                "- Đồng giá phí vận chuyển toàn quốc chỉ 30.000đ.\n" +
                "- **MIỄN PHÍ SHIP** cho mọi đơn hàng từ **300.000đ** trở lên (Mua từ 2 cây bất kỳ là được freeship ạ).\n" +
                "- Quý khách nhận hàng được mở hộp đồng kiểm tra, **thử kềm trực tiếp lên móng/da** bén ngọt mới cần thanh toán!";
        }

        if (Any(msg, "địa chỉ", "ở đâu", "showroom", "cửa hàng", "vị trí", "bản đồ", "tây ninh", "long an", "trụ sở"))
        {
            return "Dạ, cửa hàng chính thức của thương hiệu **Kềm Bến Thành** tọa lạc tại:\n" +
                "📍 **Địa chỉ**: 740 QL1A, Long An, Tây Ninh, Việt Nam.\n" +
                "📞 **Hotline hỗ trợ**: 0916 18 88 18 - 0902 62 62 92.\n" +
                "📧 **Email**: KemBenThanh@PhucAnNail.com\n\n" +
                "Quý khách có thể ghé trực tiếp cửa hàng để tự tay trải nghiệm và thử các mẫu kềm bén ngọt từ nghệ nhân rèn cốt cán của chúng tôi, hoặc đặt hàng trực tuyến trên website để được giao tận nơi hỏa tốc toàn quốc!";
        }

        if (Any(msg, "bảo hành", "đổi trả", "chế độ", "lỗi", "mẻ kềm", "rơ cốt"))
        {
            return "Dạ, tất cả sản phẩm của **Kềm Bến Thành** đều đi kèm chính sách bảo hành vàng cực kỳ uy tín:\n" +
                "- **Thời gian bảo hành**: Từ **12 đến 24 tháng** chính hãng tùy sản phẩm.\n" +
                "- **Phạm vi bảo hành**: Bảo hành kỹ thuật lỗi cốt rít, rơ cốt kềm, lỗi sứt mẻ tự nhiên do nhà sản xuất. Hỗ trợ mài bén và bảo dưỡng cốt kềm trọn đời.\n" +
                "- **Chính sách đổi trả**: Hỗ trợ 1 đổi 1 trong vòng 7 ngày đầu tiên nếu quý khách phát hiện lỗi cốt rơ hoặc kẹt rít không êm từ xưởng sản xuất.\n\n" +
                "Chúng tôi cam kết luôn đặt sự hài lòng của quý khách lên hàng đầu!";
        }

        if (Any(msg, "ship", "vận chuyển", "giao hàng", "gửi hàng", "cod", "phí ship", "free ship", "freeship"))
        {
            return "Dạ, chính sách giao nhận của **Kềm Bến Thành** cực kỳ an tâm cho khách hàng:\n" +
                "- **Giao hàng toàn quốc**: Nhận giao nhanh đến tất cả 63 tỉnh thành Việt Nam.\n" +
                "- **Phí giao hàng**: Đồng giá 30.000đ cho đơn dưới 300k.\n" +
                "- **MIỄN PHÍ VẬN CHUYỂN**: Cho mọi đơn hàng có giá trị từ **300.000đ** trở lên (tương đương mua từ 2 sản phẩm kềm trở lên).\n" +
                "- **Quyền lợi Đồng Kiểm**: Khi nhận hàng, quý khách được mở hộp kiểm tra mẫu mã và **thử cắt thử độ bén bén ngọt** của kềm trước khi thanh toán cho shipper (Ship COD).";
        }

        if (Any(msg, "đơn hàng", "tra cứu", "mã đơn", "hóa đơn", "trạng thái", "kiểm tra đơn") || msg.StartsWith("hd") || msg.Contains("hd8899"))
        {
            var match = System.Text.RegularExpressions.Regex.Match(message, "HD\\d+", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (match.Success)
            {
                var code = match.Value.ToUpperInvariant();
                var order = _store.Orders.FirstOrDefault(o => o.Id == code);
                if (order != null)
                {
                    var statusMap = new Dictionary<string, string>
                    {
                        ["processing"] = "Đang xử lý ⏳ (Cửa hàng đang liên hệ để xác minh thông tin đơn và gọi điện xác nhận)",
                        ["packaging"] = "Đang đóng gói 📦",
                        ["delivering"] = "Đang giao hàng hỏa tốc 🚚",
                        ["received"] = "Đã nhận thành công ✅"
                    };
                    var itemsStr = string.Join(", ", order.Items.Select(i => $"{i.ProductName} (x{i.Quantity})"));
                    return $"Dạ shop đã tìm thấy thông tin đơn hàng **{order.Id}** của quý khách **{order.CustomerName}**:\n" +
                        $"- **Trạng thái**: {(statusMap.TryGetValue(order.Status, out var s) ? s : order.Status)}\n" +
                        $"- **Số điện thoại**: {order.Phone}\n" +
                        $"- **Địa chỉ giao hàng**: {order.Address}\n" +
                        $"- **Sản phẩm đã mua**: {itemsStr}\n" +
                        $"- **Tổng thanh toán**: **{order.Total:N0}đ** ({order.PaymentMethod})\n\n" +
                        "Quý khách an tâm đơn hàng đang đi đúng lộ trình và sẽ sớm giao tận tay quý khách ạ!";
                }
                return $"Dạ shop chưa tìm thấy mã đơn hàng **{code}** trong hệ thống. Bạn vui lòng kiểm tra lại mã hoặc thử tra cứu mã đơn hàng mặc định của hệ thống là **HD8899** để thử nghiệm nhé!";
            }
            return "Để tra cứu trạng thái đơn hàng của mình, quý khách vui lòng nhập chính xác **mã hóa đơn** kèm theo chữ HD (ví dụ: **HD8899** hoặc mã đơn nhận được sau khi đặt hàng) để shop kiểm tra hành trình giao hàng nhanh nhất cho bạn nhé!";
        }

        if (Any(msg, "chào", "hello", "hi", "alo", "ai", "xin chào", "ở đó"))
        {
            return "Dạ xin kính chào quý khách! Em là **Trợ lý AI tư vấn trực tuyến** của thương hiệu **Kềm Bến Thành** 24/7.\n\n" +
                "Em có thể hỗ trợ quý khách các thông tin sau:\n" +
                "- ✂️ **Tư vấn loại kềm phù hợp** (nhặt da thừa, lấy khóe sâu, cắt móng dày...).\n" +
                "- 💰 **Báo giá chính xác** từng mẫu kềm & các chương trình khuyến mãi hiện có.\n" +
                "- 🚚 **Chính sách giao hàng toàn quốc & freeship** đơn từ 300k.\n" +
                "- 🛡️ **Chế độ bảo hành vàng** 12 - 24 tháng và bảo dưỡng mài bén trọn đời.\n" +
                "- 📦 **Tra cứu hành trình đơn hàng** nhanh chóng (nhập mã đơn dạng **HD8899**).\n\n" +
                "Anh/chị cần em hỗ trợ giải đáp thắc mắc nào trước ạ?";
        }

        return "Dạ, cảm ơn quý khách đã gửi tin nhắn đến **Kềm Bến Thành**!\n" +
            "Hiện tại em chưa hiểu hết câu hỏi của anh/chị, nhưng anh/chị có thể hỏi em các câu như:\n" +
            "- *\"Kềm nào nhặt da và lấy khóe tốt nhất?\"*\n" +
            "- *\"Tư vấn kềm cắt móng chân dày\"*\n" +
            "- *\"Báo giá kềm KM-506\"*\n" +
            "- *\"Bảo hành kềm như thế nào?\"*\n" +
            "- *\"Phí ship và ưu đãi giao hàng thế nào?\"*\n" +
            "- *\"Địa chỉ cửa hàng ở đâu?\"*\n" +
            "- *\"Tra cứu trạng thái đơn hàng HD8899\"*\n\n" +
            "Hoặc quý khách cũng có thể liên hệ trực tiếp số hotline **0916 18 88 18** để gặp nhân viên hỗ trợ trực tiếp nhanh nhất ạ!";
    }

    private static bool Any(string haystack, params string[] needles) =>
        needles.Any(haystack.Contains);
}
