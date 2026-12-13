using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class MenuIngredients
    {
        Guid id;
        Guid? menuId;
        Guid? inventaryId;
        decimal quantityRequired;
    }
}
