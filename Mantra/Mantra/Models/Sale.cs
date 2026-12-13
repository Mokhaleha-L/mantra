namespace Mantra.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public List<SaleItem> Items { get; set; } = new();
}

public class SaleItem
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class CheckoutRequest
{
    public string PaymentMethod { get; set; } = "Cash";
    public List<CheckoutLine> Items { get; set; } = new();
}

public class CheckoutLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
