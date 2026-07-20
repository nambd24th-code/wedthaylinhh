using KemBenThanhWeb.Data;
using KemBenThanhWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace KemBenThanhWeb.Services;

/// <summary>
/// Data-access facade backed by EF Core + SQL Server (Somee database).
/// Registered as Scoped (same lifetime as AppDbContext), so one instance is created per HTTP request.
/// Read-only properties (Products, Orders, ...) always query the database fresh — entities returned
/// are tracked by the request's DbContext, so mutating them and then calling SaveChanges() persists.
/// </summary>
public class DataStore
{
    private readonly AppDbContext _db;

    public DataStore(AppDbContext db)
    {
        _db = db;
    }

    public void SaveChanges() => _db.SaveChanges();

    // ----- Products -----
    public List<Product> Products => _db.Products.Include(p => p.Reviews).ToList();
    public List<string> Categories { get; } = new() { "Kềm cắt móng", "Kềm cắt da" };
    public List<string> Brands { get; } = new() { "Kềm Bến Thành" };

    public Product? GetProduct(string id) =>
        _db.Products.Include(p => p.Reviews).FirstOrDefault(p => p.Id == id);

    public void AddProduct(Product product)
    {
        _db.Products.Add(product);
        _db.SaveChanges();
    }

    public void DeleteProduct(string id)
    {
        var product = _db.Products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            _db.Products.Remove(product);
            _db.SaveChanges();
        }
    }

    // ----- Orders -----
    public List<Order> Orders => _db.Orders.Include(o => o.Items).OrderByDescending(o => o.Date).ToList();

    public Order AddOrder(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.Id))
        {
            order.Id = "HD" + Random.Shared.Next(100000, 999999);
        }
        if (string.IsNullOrWhiteSpace(order.Date))
        {
            order.Date = DateTime.UtcNow.ToString("yyyy-MM-dd");
        }
        _db.Orders.Add(order);
        _db.SaveChanges();
        return order;
    }

    public Order? UpdateOrderStatus(string id, string status)
    {
        var order = _db.Orders.FirstOrDefault(o => o.Id == id);
        if (order != null)
        {
            order.Status = status;
            _db.SaveChanges();
        }
        return order;
    }

    public Order? FindOrder(string code) =>
        _db.Orders.Include(o => o.Items)
            .FirstOrDefault(o => o.Id.ToLower() == code.ToLower());

    // ----- Blogs -----
    public List<Blog> Blogs => _db.Blogs.ToList();

    public Blog? GetBlog(string id) => _db.Blogs.FirstOrDefault(b => b.Id == id);

    public void AddBlog(Blog blog)
    {
        _db.Blogs.Add(blog);
        _db.SaveChanges();
    }

    public void DeleteBlog(string id)
    {
        var blog = _db.Blogs.FirstOrDefault(b => b.Id == id);
        if (blog != null)
        {
            _db.Blogs.Remove(blog);
            _db.SaveChanges();
        }
    }

    // ----- Faqs / Vouchers -----
    public List<Faq> Faqs => _db.Faqs.ToList();
    public List<Voucher> Vouchers => _db.Vouchers.ToList();

    // ----- Feedbacks -----
    public List<Feedback> Feedbacks => _db.Feedbacks.OrderByDescending(f => f.Date).ToList();

    public Feedback AddFeedback(Feedback feedback)
    {
        feedback.Id = "FB" + Random.Shared.Next(10000, 99999);
        feedback.Date = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm");
        _db.Feedbacks.Add(feedback);
        _db.SaveChanges();
        return feedback;
    }

    public Feedback? GetFeedback(string id) => _db.Feedbacks.FirstOrDefault(f => f.Id == id);

    public void DeleteFeedback(string id)
    {
        var fb = _db.Feedbacks.FirstOrDefault(f => f.Id == id);
        if (fb != null)
        {
            _db.Feedbacks.Remove(fb);
            _db.SaveChanges();
        }
    }

    // ----- Customers -----
    public CustomerAccount? FindCustomer(string username, string password) =>
        _db.Customers.FirstOrDefault(c => c.Username == username && c.Password == password);

    public bool CustomerExists(string username) =>
        _db.Customers.Any(c => c.Username == username);

    public void AddCustomer(CustomerAccount account)
    {
        _db.Customers.Add(account);
        _db.SaveChanges();
    }

    // ----- Site settings (chatbot rules + social links), single row -----
    private SiteSettings GetSettings()
    {
        var settings = _db.SiteSettings.FirstOrDefault();
        if (settings == null)
        {
            settings = new SiteSettings { Id = 1 };
            _db.SiteSettings.Add(settings);
            _db.SaveChanges();
        }
        return settings;
    }

    public SocialLinks SocialLinks
    {
        get
        {
            var s = GetSettings();
            return new SocialLinks { Facebook = s.Facebook, TikTok = s.TikTok, Zalo = s.Zalo, YouTube = s.YouTube };
        }
        set
        {
            var s = GetSettings();
            s.Facebook = value.Facebook;
            s.TikTok = value.TikTok;
            s.Zalo = value.Zalo;
            s.YouTube = value.YouTube;
            _db.SaveChanges();
        }
    }

    public string ChatbotRules
    {
        get => GetSettings().ChatbotRules;
        set
        {
            var s = GetSettings();
            s.ChatbotRules = value ?? "";
            _db.SaveChanges();
        }
    }
}
