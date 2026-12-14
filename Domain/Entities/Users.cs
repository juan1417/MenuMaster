using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Users
    {
        public Guid Id { get; set; }
        public Guid UserTypeId { get; set; }
        public Guid ContactId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Img { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public TimeSpan CreatedAt { get; set; }
    }
}
