using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Inventary
    {
        Guid id;
        string name;
        string description;
        string unitMeasure;
        decimal stock;
        decimal MminStock;
        bool isActivate;
        TimeSpan updatedAt;
    }
}
