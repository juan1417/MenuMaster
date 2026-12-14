using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Contacts
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
