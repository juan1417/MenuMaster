namespace Infrastructure.Persistence;

public sealed class InvoiceViewRow
{
    public Guid BillId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? CashierId { get; set; }
    public string? CashierName { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Tip { get; set; }
    public decimal Total { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public TimeSpan PaidAt { get; set; }
    public string Items { get; set; } = "[]";
}
