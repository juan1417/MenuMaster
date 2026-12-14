using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.UserCases
{
    public class CaseUser : IUserUseCase
    {
        private readonly IUser _repositoryUser;

        public CaseUser(IUser repositoryUser)
        {
            _repositoryUser = repositoryUser ?? throw new ArgumentNullException(nameof(repositoryUser));
        }

        public async Task<userResponse> HandleAsync(userCommand command, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            if (string.IsNullOrWhiteSpace(command.username) || string.IsNullOrWhiteSpace(command.password))
                throw new ArgumentException("Ingresar usuario y contraseña.");

            if (command.password.Length < 4 || command.password.Length > 100)
                throw new ArgumentException("Longitud de contraseña inválida.");

            var user = await _repositoryUser.validateCredentialsAsync(command.username.Trim(), command.password, ct);

            if (user is null)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos, o cuenta inactiva.");

            var userType = await _repositoryUser.getUserType(user.UserName, ct);
            if (userType is null)
                throw new InvalidOperationException("No se encontró el tipo de usuario.");

            return new userResponse(user.Id, user.Name, user.UserName, userType.Name, user.Img);
        }

        public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("El identificador del usuario es obligatorio.", nameof(id));

            var user = await _repositoryUser.getByIdAsync(id, ct);
            return ToDto(user);
        }

        public async Task<UserTypeDto?> GetUserTypeAsync(string username, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(username);
            var userType = await _repositoryUser.getUserType(username.Trim(), ct);
            return userType is null ? null : new UserTypeDto(userType.Id, userType.Name);
        }

        public async Task<ContactDto?> GetContactAsync(string username, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(username);
            var contact = await _repositoryUser.getContacts(username.Trim(), ct);
            return contact is null
                ? null
                : new ContactDto(contact.Id, contact.Email, contact.Phone, contact.Address);
        }

        public async Task<IReadOnlyList<UserDto>> GetAllStaffAsync(CancellationToken ct = default)
        {
            var users = await _repositoryUser.GetAllStaffAsync(ct);
            return users.Select(ToDto).ToArray();
        }

        public Task AddUserAsync(CreateUserCommand command, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            ValidateUserFields(command.UserTypeId, command.ContactId, command.Name, command.UserName, command.PasswordHash);

            return _repositoryUser.addUser(new Domain.Entities.Users
            {
                Id = command.Id == Guid.Empty ? Guid.NewGuid() : command.Id,
                UserTypeId = command.UserTypeId,
                ContactId = command.ContactId,
                Name = command.Name.Trim(),
                Img = command.Img ?? string.Empty,
                UserName = command.UserName.Trim(),
                PasswordHash = command.PasswordHash,
                IsActive = command.IsActive,
                CreatedAt = command.CreatedAt
            }, ct);
        }

        public void Update(UserUpdateCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);
            if (command.Id == Guid.Empty)
                throw new ArgumentException("El identificador del usuario es obligatorio.", nameof(command));

            ValidateUserFields(command.UserTypeId, command.ContactId, command.Name, command.UserName, command.PasswordHash);
            _repositoryUser.Update(new Domain.Entities.Users
            {
                Id = command.Id,
                UserTypeId = command.UserTypeId,
                ContactId = command.ContactId,
                Name = command.Name.Trim(),
                Img = command.Img ?? string.Empty,
                UserName = command.UserName.Trim(),
                PasswordHash = command.PasswordHash,
                IsActive = command.IsActive,
                CreatedAt = command.CreatedAt
            });
        }

        private static UserDto ToDto(Domain.Entities.Users user)
        {
            return new UserDto(
                user.Id,
                user.UserTypeId,
                user.ContactId,
                user.Name,
                user.Img,
                user.UserName,
                user.IsActive,
                user.CreatedAt);
        }

        private static void ValidateUserFields(
            Guid userTypeId,
            Guid contactId,
            string name,
            string username,
            string passwordHash)
        {
            if (userTypeId == Guid.Empty || contactId == Guid.Empty)
                throw new ArgumentException("El tipo de usuario y el contacto son obligatorios.");
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(username);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        }
    }
}
