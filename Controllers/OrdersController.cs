using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class OrdersController : Controller
{
    private readonly DataStore _store;

    public OrdersController(DataStore store)
    {
        _store = store;
    }

    public IActionResult Track()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Track(string orderCode)
    {
        var order = _store.FindOrder(orderCode?.Trim() ?? "");
        ViewBag.SearchedCode = orderCode;
        ViewBag.NotFound = order == null;
        return View(order);
    }
}
