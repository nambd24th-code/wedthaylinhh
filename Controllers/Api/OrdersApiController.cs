using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers.Api;

[ApiController]
[Route("api")]
public class OrdersApiController : ControllerBase
{
    private readonly DataStore _store;

    public OrdersApiController(DataStore store)
    {
        _store = store;
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok", time = DateTime.UtcNow.ToString("o") });

    [HttpGet("orders")]
    public IActionResult GetOrders() => Ok(_store.Orders);

    [HttpPost("orders")]
    public IActionResult CreateOrder([FromBody] Order order)
    {
        var saved = _store.AddOrder(order);
        return StatusCode(201, saved);
    }

    [HttpPatch("orders/{id}")]
    public IActionResult UpdateStatus(string id, [FromBody] StatusUpdateDto dto)
    {
        var order = _store.UpdateOrderStatus(id, dto.Status);
        if (order == null) return NotFound(new { error = "Order not found" });
        return Ok(order);
    }

    [HttpPost("orders/track")]
    public IActionResult TrackOrder([FromBody] TrackDto dto)
    {
        var order = _store.FindOrder(dto.OrderCode?.Trim() ?? "");
        if (order != null) return Ok(new { success = true, order });
        return Ok(new { success = false });
    }

    [HttpGet("chatbot-config")]
    public IActionResult GetChatbotConfig() => Ok(new { rules = _store.ChatbotRules });

    [HttpPost("chatbot-config")]
    public IActionResult SetChatbotConfig([FromBody] RulesDto dto)
    {
        if (dto?.Rules == null) return BadRequest(new { error = "Rules must be a string" });
        _store.ChatbotRules = dto.Rules;
        return Ok(new { success = true, rules = _store.ChatbotRules });
    }
}

public class StatusUpdateDto { public string Status { get; set; } = ""; }
public class TrackDto { public string OrderCode { get; set; } = ""; }
public class RulesDto { public string Rules { get; set; } = ""; }
