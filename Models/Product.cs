using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KemBenThanhWeb.Models;

public class Specifications
{
    public string Material { get; set; } = "";
    public string Sharpness { get; set; } = "";
    public string Origin { get; set; } = "";
    public string Warranty { get; set; } = "";
    public string Size { get; set; } = "";
    public string JawSize { get; set; } = "";
}

public class Review
{
    [Key]
    public string Id { get; set; } = "";
    public string ProductId { get; set; } = "";
    public string UserName { get; set; } = "";
    public string? UserAvatar { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public string Date { get; set; } = "";
    public List<string>? Images { get; set; }
    public string? Video { get; set; }
    public bool Approved { get; set; } = true;
}

public class Product
{
    [Key]
    public string Id { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public decimal OriginalPrice { get; set; }
    public int Stock { get; set; }
    public List<string> Images { get; set; } = new();
    public string? VideoUrl { get; set; }
    public double Rating { get; set; }
    public string Description { get; set; } = "";
    public Specifications Specifications { get; set; } = new();
    public string UsageGuide { get; set; } = "";
    public List<Review> Reviews { get; set; } = new();
    public bool IsBestSeller { get; set; }
    public bool IsNew { get; set; }

    [NotMapped]
    public int DiscountPercent =>
        OriginalPrice > 0 && OriginalPrice > Price
            ? (int)Math.Round((1 - (double)Price / (double)OriginalPrice) * 100)
            : 0;
}
