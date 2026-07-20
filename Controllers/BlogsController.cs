using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class BlogsController : Controller
{
    private readonly DataStore _store;

    public BlogsController(DataStore store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        return View(_store.Blogs.OrderByDescending(b => b.Date).ToList());
    }

    public IActionResult Detail(string slug)
    {
        var blog = _store.Blogs.FirstOrDefault(b => b.Slug == slug);
        if (blog == null) return NotFound();
        blog.Views++;
        _store.SaveChanges();
        return View(blog);
    }
}
