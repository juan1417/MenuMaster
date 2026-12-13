using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Users
    {
        Guid id;
        Guid userTypeId;
        Guid contactId;
        string name;
        string img;
        string userName;
        string passwordHash;
        bool isActive;
        TimeSpan createdAt;

    }
}
