using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface ITable
    {
        Task<Tables?> GetTablesAsync();
        Task<Tables?> GetTable(Tables table, CancellationToken ct = default);
        void add(Tables table, CancellationToken ct = default);
        void delete(Tables table, CancellationToken ct = default);
    }
}
