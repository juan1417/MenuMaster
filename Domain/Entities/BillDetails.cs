using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class BillDetails
    {
        Guid id;
        Guid? billId;
        Guid? menuId;
        int quantity;
        decimal unitPrice;
        decimal lineTotal;
    }
}
