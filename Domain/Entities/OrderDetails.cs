using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class OrderDetails
    {
        public Guid Id { get; set; }
        public Guid? OrderId { get; set; }
        public Guid? MenuId { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string KitchenStatus { get; set; } = string.Empty;
    }
}
