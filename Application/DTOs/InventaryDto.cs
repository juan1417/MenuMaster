namespace Application.DTOs
{
    public record InventaryDto(
        Guid Id,
        string Name,
        string Description,
        string UnitMeasure,
        decimal Stock,
        decimal MminStock,
        bool IsActivate,
        TimeSpan UpdatedAt);
}
