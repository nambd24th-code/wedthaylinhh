namespace KemBenThanhWeb.Models;

public class CartItem
{
    public string ProductId { get; set; } = "";
    public int Quantity { get; set; }
}

public class CartLine
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal LineTotal => Product.Price * Quantity;
}

public class ChatHistoryItem
{
    public string Role { get; set; } = "user"; // user | model
    public string Text { get; set; } = "";
}

public class ChatRequest
{
    public string Message { get; set; } = "";
    public List<ChatHistoryItem>? History { get; set; }
}

public class ChatResponse
{
    public string Text { get; set; } = "";
}
