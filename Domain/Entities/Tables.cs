using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Tables
    {
        public Guid Id { get; set; }
        public int Number { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
