using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Menu
    {
        Guid id;
        Guid? menuTypeId;
        string name;
        string? img;
        string description;
        decimal price;
        bool isAvaliable;

    }
}
