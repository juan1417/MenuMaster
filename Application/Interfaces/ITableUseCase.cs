using Application.DTOs;

namespace Application.Interfaces
{
    public interface ITableUseCase
    {
        Task<TableDto?> GetTablesAsync();
        Task<TableDto?> GetTableAsync(Guid id, CancellationToken ct = default);
        void Add(TableDto table, CancellationToken ct = default);
        void Delete(Guid id, CancellationToken ct = default);
    }
}
