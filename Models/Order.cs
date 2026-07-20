using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KemBenThanhWeb.Models;

public class OrderItem
{
    [Key]
    public int Id { get; set; }
    public string OrderId { get; set; } = "";
    public string ProductId { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Image { get; set; } = "";
}

public class Order
{
    [Key]
    public string Id { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public List<OrderItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Total { get; set; }

    // COD | Chuyen khoan | QR Code | Vi MoMo | Vi ZaloPay | Visa/Mastercard
    public string PaymentMethod { get; set; } = "COD";

    // processing | packaging | delivering | received
    public string Status { get; set; } = "processing";
    public string Date { get; set; } = "";

    [NotMapped]
    public string StatusLabel => Status switch
    {
        "processing" => "Đang xử lý",
        "packaging" => "Đang đóng gói",
        "delivering" => "Đang giao hàng",
        "received" => "Đã nhận hàng",
        _ => Status
    };
}
