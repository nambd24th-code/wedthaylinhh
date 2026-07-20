using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class HomeController : Controller
{
    private readonly DataStore _store;

    public HomeController(DataStore store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        ViewBag.BestSellers = _store.Products.Where(p => p.IsBestSeller).ToList();
        ViewBag.NewProducts = _store.Products.Where(p => p.IsNew).ToList();
        ViewBag.Blogs = _store.Blogs.OrderByDescending(b => b.Date).Take(3).ToList();
        return View(_store.Products);
    }

    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Contact(string name, string contact, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            ViewBag.Error = "Vui lòng nhập nội dung góp ý!";
            return View();
        }

        _store.AddFeedback(new Feedback
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Khách ẩn danh" : name,
            Contact = contact ?? "",
            Message = message
        });

        ViewBag.Success = "Cảm ơn quý khách đã gửi góp ý! Chúng tôi sẽ phản hồi sớm nhất có thể.";
        return View();
    }

    public IActionResult Faq()
    {
        return View(_store.Faqs);
    }

    public IActionResult Error()
    {
        return View();
    }
}
