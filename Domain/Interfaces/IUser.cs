using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUser
    {
        Task<Users?> validateCredentialsAsync(string username, string password, CancellationToken ct = default);
        Task<Users> getByIdAsync(Guid id, CancellationToken ct = default);
        Task<UserTypes?> getUserType(string Username, CancellationToken ct = default);
        Task<Contacts?> getContacts(string Username, CancellationToken ct = default);
        Task<IReadOnlyList<Users>> GetAllStaffAsync(CancellationToken ct = default);
        Task addUser(Users user, CancellationToken ct = default);
        void Update(Users user);
    }
}
