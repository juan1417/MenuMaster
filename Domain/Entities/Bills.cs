using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Bills
    {
        Guid id;
        Guid? orderIde;
        Guid? cashierId;
        decimal subtotal;
        decimal tax;
        decimal tip;
        decimal total;
        string paymentMethod;
        TimeSpan paidAt;
    }
}
