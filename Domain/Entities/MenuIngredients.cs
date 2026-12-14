using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class MenuIngredients
    {
        public Guid Id { get; set; }
        public Guid? MenuId { get; set; }
        public Guid? InventaryId { get; set; }
        public decimal QuantityRequired { get; set; }
    }
}
