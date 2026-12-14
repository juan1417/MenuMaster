using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UserCases
{
    public class CaseMenu : IMenuUseCase
    {
        private readonly IMenu _repositoryMenu;

        public CaseMenu(IMenu repositoryMenu)
        {
            _repositoryMenu = repositoryMenu ?? throw new ArgumentNullException(nameof(repositoryMenu));
        }

        public async Task<MenuDto?> GetMenusAsync()
        {
            var menu = await _repositoryMenu.getMenus();
            return menu is null ? null : ToDto(menu);
        }

        public async Task<MenuTypeDto?> GetTypeMenusAsync()
        {
            var type = await _repositoryMenu.getTypeMenus();
            return type is null ? null : ToDto(type);
        }

        public void UpdateType(MenuTypeDto type)
        {
            ArgumentNullException.ThrowIfNull(type);
            _repositoryMenu.updateType(new MenuTypes
            {
                Id = type.Id,
                Name = type.Name,
                DisplayOrder = type.DisplayOrder
            });
        }

        public void Update(MenuDto menu)
        {
            ArgumentNullException.ThrowIfNull(menu);
            _repositoryMenu.update(new Menu
            {
                Id = menu.Id,
                MenuTypeId = menu.MenuTypeId,
                Name = menu.Name,
                Img = menu.Img,
                Description = menu.Description,
                Price = menu.Price,
                IsAvaliable = menu.IsAvaliable
            });
        }

        private static MenuDto ToDto(Menu menu)
        {
            return new MenuDto(
                menu.Id,
                menu.MenuTypeId,
                menu.Name,
                menu.Img,
                menu.Description,
                menu.Price,
                menu.IsAvaliable);
        }

        private static MenuTypeDto ToDto(MenuTypes type)
        {
            return new MenuTypeDto(type.Id, type.Name, type.DisplayOrder);
        }
    }
}
