using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Orders
    {
        Guid id;
        Guid? tableID;
        Guid? waiterID;
        string status;
        TimeSpan TimeSpan;
    }
}
