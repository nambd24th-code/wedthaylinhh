using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class AdminController : Controller
{
    private const string AdminSessionKey = "admin_authenticated";
    private readonly DataStore _store;
    private readonly IWebHostEnvironment _env;

    public AdminController(DataStore store, IWebHostEnvironment env)
    {
        _store = store;
        _env = env;
    }

    private bool IsAuthenticated => HttpContext.Session.GetString(AdminSessionKey) == "true";

    private IActionResult? RequireAuth()
    {
        if (!IsAuthenticated) return RedirectToAction("Login");
        return null;
    }

    /// <summary>
    /// Saves an uploaded image file (from the admin's computer) into wwwroot/images/uploads
    /// and returns the public relative URL (e.g. "/images/uploads/xxxx.jpg"), or null if no file was provided.
    /// </summary>
    private async Task<string?> SaveUploadedImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext)) return null;

        var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/images/uploads/{fileName}";
    }

    public IActionResult Login()
    {
        if (IsAuthenticated) return RedirectToAction("Dashboard");
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        // Same credentials as the original React admin panel: admin/admin or admin/kembenthanh2026
        if (username == "admin" && (password == "admin" || password == "kembenthanh2026"))
        {
            HttpContext.Session.SetString(AdminSessionKey, "true");
            return RedirectToAction("Dashboard");
        }
        ViewBag.Error = "Tài khoản hoặc mật khẩu Quản trị viên không chính xác!";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Remove(AdminSessionKey);
        return RedirectToAction("Login");
    }

    public IActionResult Dashboard()
    {
        if (RequireAuth() is { } redirect) return redirect;

        ViewBag.TotalRevenue = _store.Orders.Sum(o => o.Total);
        ViewBag.TotalOrders = _store.Orders.Count;
        ViewBag.TotalProducts = _store.Products.Count;
        ViewBag.PendingOrders = _store.Orders.Count(o => o.Status == "processing");
        ViewBag.UnreadFeedbacks = _store.Feedbacks.Count(f => !f.IsRead);
        return View();
    }

    // ----- Products -----
    public IActionResult Products()
    {
        if (RequireAuth() is { } redirect) return redirect;
        return View(_store.Products);
    }

    public IActionResult ProductEdit(string? id)
    {
        if (RequireAuth() is { } redirect) return redirect;
        var product = id == null ? new Product { Id = "prod-" + Guid.NewGuid().ToString("N")[..6] } : _store.GetProduct(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> ProductEdit(Product model, bool isNewProduct, IFormFile? imageFile)
    {
        if (RequireAuth() is { } redirect) return redirect;

        var uploadedImageUrl = await SaveUploadedImageAsync(imageFile);

        if (isNewProduct)
        {
            model.Images = new List<string> { uploadedImageUrl ?? "/images/kem_km506_1782618608126.jpg" };
            _store.AddProduct(model);
        }
        else
        {
            var existing = _store.GetProduct(model.Id);
            if (existing != null)
            {
                existing.Code = model.Code;
                existing.Name = model.Name;
                existing.Category = model.Category;
                existing.Brand = model.Brand;
                existing.Price = model.Price;
                existing.OriginalPrice = model.OriginalPrice;
                existing.Stock = model.Stock;
                existing.Description = model.Description;
                existing.IsBestSeller = model.IsBestSeller;
                existing.IsNew = model.IsNew;
                if (uploadedImageUrl != null)
                {
                    existing.Images = new List<string> { uploadedImageUrl };
                }
                _store.SaveChanges();
            }
        }
        TempData["Message"] = "Đã lưu sản phẩm thành công!";
        return RedirectToAction("Products");
    }

    [HttpPost]
    public IActionResult ProductDelete(string id)
    {
        if (RequireAuth() is { } redirect) return redirect;
        _store.DeleteProduct(id);
        return RedirectToAction("Products");
    }

    // ----- Orders -----
    public IActionResult Orders()
    {
        if (RequireAuth() is { } redirect) return redirect;
        return View(_store.Orders);
    }

    [HttpPost]
    public IActionResult UpdateOrderStatus(string id, string status)
    {
        if (RequireAuth() is { } redirect) return redirect;
        _store.UpdateOrderStatus(id, status);
        return RedirectToAction("Orders");
    }

    // ----- Blogs -----
    public IActionResult Blogs()
    {
        if (RequireAuth() is { } redirect) return redirect;
        return View(_store.Blogs);
    }

    public IActionResult BlogEdit(string? id)
    {
        if (RequireAuth() is { } redirect) return redirect;
        var blog = id == null
            ? new Blog { Id = "blog-" + Guid.NewGuid().ToString("N")[..6], Date = DateTime.UtcNow.ToString("yyyy-MM-dd") }
            : _store.Blogs.FirstOrDefault(b => b.Id == id);
        if (blog == null) return NotFound();
        return View(blog);
    }

    [HttpPost]
    public async Task<IActionResult> BlogEdit(Blog model, bool isNew, IFormFile? imageFile)
    {
        if (RequireAuth() is { } redirect) return redirect;

        if (string.IsNullOrWhiteSpace(model.Slug))
        {
            model.Slug = model.Title.ToLowerInvariant()
                .Replace(" ", "-");
        }

        var uploadedImageUrl = await SaveUploadedImageAsync(imageFile);
        if (uploadedImageUrl != null)
        {
            model.Image = uploadedImageUrl;
        }

        if (isNew)
        {
            if (string.IsNullOrWhiteSpace(model.Image))
            {
                model.Image = "/images/banner_kem_benthanh_1782619069684.jpg";
            }
            _store.AddBlog(model);
        }
        else
        {
            var existing = _store.GetBlog(model.Id);
            if (existing != null)
            {
                existing.Title = model.Title;
                existing.Summary = model.Summary;
                existing.Content = model.Content;
                existing.Author = model.Author;
                if (uploadedImageUrl != null)
                {
                    existing.Image = uploadedImageUrl;
                }
                _store.SaveChanges();
            }
        }
        TempData["Message"] = "Đã lưu bài viết thành công!";
        return RedirectToAction("Blogs");
    }

    [HttpPost]
    public IActionResult BlogDelete(string id)
    {
        if (RequireAuth() is { } redirect) return redirect;
        _store.DeleteBlog(id);
        return RedirectToAction("Blogs");
    }

    // ----- Feedbacks -----
    public IActionResult Feedbacks()
    {
        if (RequireAuth() is { } redirect) return redirect;
        return View(_store.Feedbacks);
    }

    [HttpPost]
    public IActionResult FeedbackMarkRead(string id)
    {
        if (RequireAuth() is { } redirect) return redirect;
        var fb = _store.GetFeedback(id);
        if (fb != null)
        {
            fb.IsRead = true;
            _store.SaveChanges();
        }
        return RedirectToAction("Feedbacks");
    }

    [HttpPost]
    public IActionResult FeedbackDelete(string id)
    {
        if (RequireAuth() is { } redirect) return redirect;
        _store.DeleteFeedback(id);
        return RedirectToAction("Feedbacks");
    }

    // ----- Chatbot Config -----
    public IActionResult ChatbotConfig()
    {
        if (RequireAuth() is { } redirect) return redirect;
        return View((object)_store.ChatbotRules);
    }

    [HttpPost]
    public IActionResult ChatbotConfig(string rules)
    {
        if (RequireAuth() is { } redirect) return redirect;
        _store.ChatbotRules = rules ?? "";
        TempData["Message"] = "Đã cập nhật kịch bản chatbot!";
        return RedirectToAction("ChatbotConfig");
    }

    // ----- Social Links -----
    public IActionResult SocialLinks()
    {
        if (RequireAuth() is { } redirect) return redirect;
        return View(_store.SocialLinks);
    }

    [HttpPost]
    public IActionResult SocialLinks(SocialLinks model)
    {
        if (RequireAuth() is { } redirect) return redirect;
        _store.SocialLinks = model;
        TempData["Message"] = "Đã cập nhật liên kết mạng xã hội!";
        return RedirectToAction("SocialLinks");
    }
}
