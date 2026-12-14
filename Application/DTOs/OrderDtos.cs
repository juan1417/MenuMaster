namespace Application.DTOs
{
    public record OrderDto(Guid Id, Guid? TableID, Guid? WaiterID, string Status, TimeSpan TimeSpan);

    public record OrderDetailsDto(
        Guid Id,
        Guid? OrderId,
        Guid? MenuId,
        int Quantity,
        int UnitPrice,
        string Notes,
        string KitchenStatus);
}
