using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Orders
    {
        public Guid Id { get; set; }
        public Guid? TableID { get; set; }
        public Guid? WaiterID { get; set; }
        public string Status { get; set; } = string.Empty;
        public TimeSpan TimeSpan { get; set; }
    }
}
