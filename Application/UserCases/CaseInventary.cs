using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UserCases
{
    public class CaseInventary : IInventaryUseCase
    {
        private readonly IInventary _repositoryInventary;

        public CaseInventary(IInventary repositoryInventary)
        {
            _repositoryInventary = repositoryInventary ?? throw new ArgumentNullException(nameof(repositoryInventary));
        }

        public async Task<InventaryDto?> GetInventaryAsync()
        {
            var inventary = await _repositoryInventary.getInventaryAsync();
            return inventary is null ? null : ToDto(inventary);
        }

        public async Task<InventaryDto?> UpdateInventaryAsync(InventaryDto inventary)
        {
            ArgumentNullException.ThrowIfNull(inventary);
            var updated = await _repositoryInventary.updateInventaryAsync(ToEntity(inventary));
            return updated is null ? null : ToDto(updated);
        }

        public async Task<InventaryDto?> GetInventaryByNameAsync(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            var inventary = await _repositoryInventary.getInventaryByName(name.Trim());
            return inventary is null ? null : ToDto(inventary);
        }

        private static InventaryDto ToDto(Inventary inventary)
        {
            return new InventaryDto(
                inventary.Id,
                inventary.Name,
                inventary.Description,
                inventary.UnitMeasure,
                inventary.Stock,
                inventary.MminStock,
                inventary.IsActivate,
                inventary.UpdatedAt);
        }

        private static Inventary ToEntity(InventaryDto inventary)
        {
            return new Inventary
            {
                Id = inventary.Id,
                Name = inventary.Name,
                Description = inventary.Description,
                UnitMeasure = inventary.UnitMeasure,
                Stock = inventary.Stock,
                MminStock = inventary.MminStock,
                IsActivate = inventary.IsActivate,
                UpdatedAt = inventary.UpdatedAt
            };
        }
    }
}
