using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record userCommand(string username, string password);
    public record userResponse(Guid id, string name, string username, string role, string? img);
}
