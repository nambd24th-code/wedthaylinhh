using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "cart";
    private const string VoucherSessionKey = "voucher";
    private readonly DataStore _store;

    public CartController(DataStore store)
    {
        _store = store;
    }

    private List<CartItem> GetCart() => HttpContext.Session.GetObject<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
    private void SaveCart(List<CartItem> cart) => HttpContext.Session.SetObject(CartSessionKey, cart);

    private List<CartLine> BuildLines(List<CartItem> cart)
    {
        var lines = new List<CartLine>();
        foreach (var item in cart)
        {
            var product = _store.GetProduct(item.ProductId);
            if (product != null)
                lines.Add(new CartLine { Product = product, Quantity = item.Quantity });
        }
        return lines;
    }

    public IActionResult Index()
    {
        var lines = BuildLines(GetCart());
        var voucher = HttpContext.Session.GetObject<Voucher>(VoucherSessionKey);
        ViewBag.Voucher = voucher;
        return View(lines);
    }

    [HttpPost]
    public IActionResult Add(string productId, int quantity = 1)
    {
        var cart = GetCart();
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);
        if (existing != null) existing.Quantity += quantity;
        else cart.Add(new CartItem { ProductId = productId, Quantity = Math.Max(1, quantity) });
        SaveCart(cart);

        var returnUrl = Request.Headers["Referer"].ToString();
        return string.IsNullOrEmpty(returnUrl) ? RedirectToAction("Index") : Redirect(returnUrl);
    }

    [HttpPost]
    public IActionResult UpdateQuantity(string productId, int delta)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item != null)
        {
            item.Quantity += delta;
            if (item.Quantity <= 0) cart.Remove(item);
        }
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(string productId)
    {
        var cart = GetCart();
        cart.RemoveAll(c => c.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult ApplyVoucher(string code)
    {
        var voucher = _store.Vouchers.FirstOrDefault(v => string.Equals(v.Code, code, StringComparison.OrdinalIgnoreCase));
        var subtotal = BuildLines(GetCart()).Sum(l => l.LineTotal);

        if (voucher == null)
        {
            TempData["VoucherError"] = "Mã giảm giá không hợp lệ!";
        }
        else if (subtotal < voucher.MinOrder)
        {
            TempData["VoucherError"] = $"Đơn hàng cần tối thiểu {voucher.MinOrder:N0}đ để áp dụng mã này!";
        }
        else
        {
            HttpContext.Session.SetObject(VoucherSessionKey, voucher);
            TempData["VoucherSuccess"] = "Áp dụng mã giảm giá thành công!";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult RemoveVoucher()
    {
        HttpContext.Session.Remove(VoucherSessionKey);
        return RedirectToAction("Index");
    }

    public IActionResult Checkout()
    {
        var lines = BuildLines(GetCart());
        if (!lines.Any()) return RedirectToAction("Index");

        ViewBag.Voucher = HttpContext.Session.GetObject<Voucher>(VoucherSessionKey);
        return View(lines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PlaceOrder(string customerName, string phone, string email, string address, string paymentMethod)
    {
        var lines = BuildLines(GetCart());
        if (!lines.Any()) return RedirectToAction("Index");

        var subtotal = lines.Sum(l => l.LineTotal);
        var voucher = HttpContext.Session.GetObject<Voucher>(VoucherSessionKey);
        decimal discount = 0;
        if (voucher != null && subtotal >= voucher.MinOrder)
        {
            discount = voucher.Type == "percent" ? Math.Round(subtotal * voucher.Discount / 100m) : voucher.Discount;
        }

        var shippingFee = (subtotal - discount) >= 300000 ? 0 : 30000;
        var total = subtotal - discount + shippingFee;

        var order = new Order
        {
            CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Khách hàng" : customerName,
            Phone = phone ?? "",
            Email = email ?? "",
            Address = address ?? "",
            Items = lines.Select(l => new OrderItem
            {
                ProductId = l.Product.Id,
                ProductName = l.Product.Name,
                ProductCode = l.Product.Code,
                Price = l.Product.Price,
                Quantity = l.Quantity,
                Image = l.Product.Images.FirstOrDefault() ?? ""
            }).ToList(),
            Subtotal = subtotal,
            Discount = discount,
            ShippingFee = shippingFee,
            Total = total,
            PaymentMethod = string.IsNullOrWhiteSpace(paymentMethod) ? "COD" : paymentMethod,
            Status = "processing"
        };

        _store.AddOrder(order);

        // Clear cart & voucher after successful order
        HttpContext.Session.Remove(CartSessionKey);
        HttpContext.Session.Remove(VoucherSessionKey);

        return RedirectToAction("Success", new { id = order.Id });
    }

    public IActionResult Success(string id)
    {
        var order = _store.FindOrder(id);
        if (order == null) return RedirectToAction("Index", "Home");
        return View(order);
    }
}
