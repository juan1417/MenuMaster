using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Bills
    {
        public Guid Id { get; set; }
        public Guid? OrderIde { get; set; }
        public Guid? CashierId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Tip { get; set; }
        public decimal Total { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public TimeSpan PaidAt { get; set; }
    }
}
