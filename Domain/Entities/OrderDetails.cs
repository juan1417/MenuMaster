using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class OrderDetails
    {
        Guid id;
        Guid? orderId;
        Guid? menuId;
        int quantity;
        int unitPrice;
        string notes;
        string kitchenStatus;
    }
}
