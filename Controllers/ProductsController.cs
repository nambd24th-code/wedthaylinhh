using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class ProductsController : Controller
{
    private readonly DataStore _store;

    public ProductsController(DataStore store)
    {
        _store = store;
    }

    // GET /Products?category=..&brand=..&q=..
    public IActionResult Index(string? category, string? brand, string? q, string? sort)
    {
        var products = _store.Products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category) && category != "Tất cả")
            products = products.Where(p => p.Category == category);

        if (!string.IsNullOrWhiteSpace(brand) && brand != "Tất cả")
            products = products.Where(p => p.Brand == brand);

        if (!string.IsNullOrWhiteSpace(q))
            products = products.Where(p =>
                p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(q, StringComparison.OrdinalIgnoreCase));

        products = sort switch
        {
            "price-asc" => products.OrderBy(p => p.Price),
            "price-desc" => products.OrderByDescending(p => p.Price),
            "rating" => products.OrderByDescending(p => p.Rating),
            _ => products
        };

        ViewBag.Categories = new List<string> { "Tất cả" }.Concat(_store.Categories).ToList();
        ViewBag.Brands = new List<string> { "Tất cả" }.Concat(_store.Brands).ToList();
        ViewBag.SelectedCategory = category ?? "Tất cả";
        ViewBag.SelectedBrand = brand ?? "Tất cả";
        ViewBag.Query = q ?? "";
        ViewBag.Sort = sort ?? "";

        return View(products.ToList());
    }

    // GET /Products/Detail/prod-1
    public IActionResult Detail(string id)
    {
        var product = _store.GetProduct(id);
        if (product == null) return NotFound();

        ViewBag.RelatedProducts = _store.Products
            .Where(p => p.Category == product.Category && p.Id != product.Id)
            .Take(4)
            .ToList();

        var wishlist = HttpContext.Session.GetObject<List<string>>("wishlist") ?? new List<string>();
        var compare = HttpContext.Session.GetObject<List<string>>("compare") ?? new List<string>();
        ViewBag.InWishlist = wishlist.Contains(id);
        ViewBag.InCompare = compare.Contains(id);

        return View(product);
    }

    // POST /Products/AddReview
    [HttpPost]
    public IActionResult AddReview(string productId, string userName, int rating, string comment)
    {
        var product = _store.GetProduct(productId);
        if (product != null && !string.IsNullOrWhiteSpace(comment))
        {
            product.Reviews.Insert(0, new Review
            {
                Id = "rev-" + Guid.NewGuid().ToString("N")[..8],
                ProductId = product.Id,
                UserName = string.IsNullOrWhiteSpace(userName) ? "Khách ẩn danh" : userName,
                Rating = Math.Clamp(rating, 1, 5),
                Comment = comment,
                Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                Approved = true
            });
            _store.SaveChanges();
            TempData["Message"] = "Cảm ơn quý khách đã đánh giá sản phẩm!";
        }
        return RedirectToAction("Detail", new { id = productId });
    }

    // POST /Products/ToggleWishlist
    [HttpPost]
    public IActionResult ToggleWishlist(string productId)
    {
        var wishlist = HttpContext.Session.GetObject<List<string>>("wishlist") ?? new List<string>();
        if (!wishlist.Remove(productId)) wishlist.Add(productId);
        HttpContext.Session.SetObject("wishlist", wishlist);
        return RedirectToAction("Detail", new { id = productId });
    }

    // POST /Products/ToggleCompare
    [HttpPost]
    public IActionResult ToggleCompare(string productId)
    {
        var compare = HttpContext.Session.GetObject<List<string>>("compare") ?? new List<string>();
        if (!compare.Remove(productId) && compare.Count < 3) compare.Add(productId);
        HttpContext.Session.SetObject("compare", compare);
        return RedirectToAction("Detail", new { id = productId });
    }

    public IActionResult Wishlist()
    {
        var wishlist = HttpContext.Session.GetObject<List<string>>("wishlist") ?? new List<string>();
        var products = _store.Products.Where(p => wishlist.Contains(p.Id)).ToList();
        return View(products);
    }

    public IActionResult Compare()
    {
        var compare = HttpContext.Session.GetObject<List<string>>("compare") ?? new List<string>();
        var products = _store.Products.Where(p => compare.Contains(p.Id)).ToList();
        return View(products);
    }
}
