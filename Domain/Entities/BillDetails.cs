using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class BillDetails
    {
        public Guid Id { get; set; }
        public Guid? BillId { get; set; }
        public Guid? MenuId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
