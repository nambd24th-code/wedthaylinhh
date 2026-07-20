using System.ComponentModel.DataAnnotations;

namespace KemBenThanhWeb.Models;

public class Blog
{
    [Key]
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Content { get; set; } = "";
    public string Image { get; set; } = "";
    public string Author { get; set; } = "";
    public string Date { get; set; } = "";
    public string Slug { get; set; } = "";
    public int Views { get; set; }
}

public class Faq
{
    [Key]
    public string Id { get; set; } = "";
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
}

public class Voucher
{
    [Key]
    public string Code { get; set; } = "";
    public decimal Discount { get; set; }
    public string Type { get; set; } = "percent"; // percent | amount
    public decimal MinOrder { get; set; }
    public string Desc { get; set; } = "";
}

public class SocialLinks
{
    public string Facebook { get; set; } = "";
    public string TikTok { get; set; } = "";
    public string Zalo { get; set; } = "";
    public string YouTube { get; set; } = "";
}

public class Feedback
{
    [Key]
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Contact { get; set; } = ""; // phone or email
    public string Message { get; set; } = "";
    public string Date { get; set; } = "";
    public bool IsRead { get; set; } = false;
}

public class CustomerAccount
{
    [Key]
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
}

/// <summary>
/// Single-row settings table: holds the chatbot rules text and social media links
/// (replaces the two loose fields that used to live directly on DataStore).
/// </summary>
public class SiteSettings
{
    [Key]
    public int Id { get; set; } = 1;
    public string Facebook { get; set; } = "";
    public string TikTok { get; set; } = "";
    public string Zalo { get; set; } = "";
    public string YouTube { get; set; } = "";
    public string ChatbotRules { get; set; } =
        "Tập trung tư vấn Kềm cắt da KD-501 mạ vàng cao cấp khi khách hỏi về kềm cắt da tốt nhất, " +
        "và Kềm cắt móng KM-506 hoặc KM-501 khi hỏi về kềm cắt móng.";
}
