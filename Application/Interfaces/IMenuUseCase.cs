using Application.DTOs;

namespace Application.Interfaces
{
    public interface IMenuUseCase
    {
        Task<MenuDto?> GetMenusAsync();
        Task<MenuTypeDto?> GetTypeMenusAsync();
        void UpdateType(MenuTypeDto type);
        void Update(MenuDto menu);
    }
}
