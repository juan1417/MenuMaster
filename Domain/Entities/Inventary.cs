using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Inventary
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UnitMeasure { get; set; } = string.Empty;
        public decimal Stock { get; set; }
        public decimal MminStock { get; set; }
        public bool IsActivate { get; set; }
        public TimeSpan UpdatedAt { get; set; }
    }
}
