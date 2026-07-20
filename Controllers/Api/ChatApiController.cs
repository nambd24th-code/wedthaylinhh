using Microsoft.AspNetCore.Mvc;
using KemBenThanhWeb.Models;
using KemBenThanhWeb.Services;

namespace KemBenThanhWeb.Controllers.Api;

[ApiController]
[Route("api/chat")]
public class ChatApiController : ControllerBase
{
    private readonly ChatBotService _chatBot;

    public ChatApiController(ChatBotService chatBot)
    {
        _chatBot = chatBot;
    }

    // POST /api/chat  { message, history }
    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Post([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Message))
            return BadRequest(new { error = "Message is required" });

        var text = await _chatBot.GetReplyAsync(request.Message, request.History);
        return Ok(new ChatResponse { Text = text });
    }
}
