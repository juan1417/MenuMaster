using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Menu
    {
        public Guid Id { get; set; }
        public Guid? MenuTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Img { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvaliable { get; set; }
    }
}
