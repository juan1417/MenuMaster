using Application.DTOs;

namespace Application.Interfaces
{
    public interface IInventaryUseCase
    {
        Task<InventaryDto?> GetInventaryAsync();
        Task<InventaryDto?> UpdateInventaryAsync(InventaryDto inventary);
        Task<InventaryDto?> GetInventaryByNameAsync(string name);
    }
}
