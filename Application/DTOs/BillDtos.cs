namespace Application.DTOs
{
    public record BillDto(
        Guid Id,
        Guid? OrderIde,
        Guid? CashierId,
        decimal Subtotal,
        decimal Tax,
        decimal Tip,
        decimal Total,
        string PaymentMethod,
        TimeSpan PaidAt);

    public record BillDetailsDto(
        Guid Id,
        Guid? BillId,
        Guid? MenuId,
        int Quantity,
        decimal UnitPrice,
        decimal LineTotal);
}
