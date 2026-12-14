namespace Application.DTOs
{
    public record MenuDto(
        Guid Id,
        Guid? MenuTypeId,
        string Name,
        string? Img,
        string Description,
        decimal Price,
        bool IsAvaliable);

    public record MenuTypeDto(Guid Id, string Name, int DisplayOrder);
}
