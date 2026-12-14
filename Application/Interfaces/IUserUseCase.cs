using Application.DTOs;

namespace Application.Interfaces
{
    public interface IUserUseCase
    {
        Task<userResponse> HandleAsync(userCommand command, CancellationToken ct = default);
        Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<UserTypeDto?> GetUserTypeAsync(string username, CancellationToken ct = default);
        Task<ContactDto?> GetContactAsync(string username, CancellationToken ct = default);
        Task<IReadOnlyList<UserDto>> GetAllStaffAsync(CancellationToken ct = default);
        Task AddUserAsync(CreateUserCommand command, CancellationToken ct = default);
        void Update(UserUpdateCommand command);
    }
}
