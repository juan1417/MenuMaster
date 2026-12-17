namespace Infrastructure.Persistence;

public sealed class PaymentViewRow
{
    public Guid PaymentId { get; set; }
    public Guid BillId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? CashierId { get; set; }
    public string? CashierName { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public TimeSpan PaidAt { get; set; }
    public decimal Amount { get; set; }
}
