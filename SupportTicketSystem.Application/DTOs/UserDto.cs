using SupportTicketSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.DTOs
{
    public record UserDto(Guid Id, string FullName, string Email, string Role, bool IsActive)
    {
        public static UserDto FromUser(User user) =>
            new(user.Id, user.FullName, user.Email, user.Role.ToString(), user.IsActive);
    }
}
