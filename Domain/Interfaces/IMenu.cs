using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IMenu
    {
        Task<Menu?> getMenus();
        Task<MenuTypes?> getTypeMenus();
        void updateType(MenuTypes type);
        void update(Menu menu);
    }
}
