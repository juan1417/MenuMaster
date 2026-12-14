using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IInventary
    {
        Task<Inventary?> getInventaryAsync();
        Task<Inventary?> updateInventaryAsync(Inventary inventary);
        Task<Inventary?> getInventaryByName(string name);
    }
}
