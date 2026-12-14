using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UserCases
{
    public class CaseTable : ITableUseCase
    {
        private readonly ITable _repositoryTable;

        public CaseTable(ITable repositoryTable)
        {
            _repositoryTable = repositoryTable ?? throw new ArgumentNullException(nameof(repositoryTable));
        }

        public async Task<TableDto?> GetTablesAsync()
        {
            var table = await _repositoryTable.GetTablesAsync();
            return table is null ? null : ToDto(table);
        }

        public async Task<TableDto?> GetTableAsync(Guid id, CancellationToken ct = default)
        {
            var table = await _repositoryTable.GetTable(new Tables { Id = id }, ct);
            return table is null ? null : ToDto(table);
        }

        public void Add(TableDto table, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(table);
            _repositoryTable.add(new Tables
            {
                Id = table.Id,
                Number = table.Number,
                Capacity = table.Capacity,
                Status = table.Status
            }, ct);
        }

        public void Delete(Guid id, CancellationToken ct = default)
        {
            _repositoryTable.delete(new Tables { Id = id }, ct);
        }

        private static TableDto ToDto(Tables table)
        {
            return new TableDto(table.Id, table.Number, table.Capacity, table.Status);
        }
    }
}
