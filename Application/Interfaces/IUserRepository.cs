using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace Application.Interfaces
{
    public interface IUserRepository
    {
        void ValidateToken(string token);
        void initSeccion(Users user);
    }
}
