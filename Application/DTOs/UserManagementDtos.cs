namespace Application.DTOs
{
    public record UserDto(
        Guid Id,
        Guid UserTypeId,
        Guid ContactId,
        string Name,
        string Img,
        string UserName,
        bool IsActive,
        TimeSpan CreatedAt);

    public record UserTypeDto(Guid Id, string Name);

    public record ContactDto(Guid Id, string Email, string Phone, string Address);

    public record CreateUserCommand(
        Guid Id,
        Guid UserTypeId,
        Guid ContactId,
        string Name,
        string? Img,
        string UserName,
        string PasswordHash,
        bool IsActive,
        TimeSpan CreatedAt);

    public record UserUpdateCommand(
        Guid Id,
        Guid UserTypeId,
        Guid ContactId,
        string Name,
        string? Img,
        string UserName,
        string PasswordHash,
        bool IsActive,
        TimeSpan CreatedAt);
}
