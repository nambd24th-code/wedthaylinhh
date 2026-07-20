using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class AccountController : Controller
{
    private const string CustomerSessionKey = "customer";
    private readonly DataStore _store;

    public AccountController(DataStore store)
    {
        _store = store;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        var account = _store.FindCustomer(username, password);
        if (account == null)
        {
            ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác!";
            return View();
        }

        HttpContext.Session.SetObject(CustomerSessionKey, account);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(CustomerAccount model)
    {
        if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
        {
            ViewBag.Error = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!";
            return View(model);
        }

        if (_store.CustomerExists(model.Username))
        {
            ViewBag.Error = "Tài khoản này đã tồn tại!";
            return View(model);
        }

        _store.AddCustomer(model);
        HttpContext.Session.SetObject(CustomerSessionKey, model);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Remove(CustomerSessionKey);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Profile()
    {
        var customer = HttpContext.Session.GetObject<CustomerAccount>(CustomerSessionKey);
        if (customer == null) return RedirectToAction("Login");
        return View(customer);
    }
}
