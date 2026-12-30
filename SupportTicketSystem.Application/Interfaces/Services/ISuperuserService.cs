using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.Interfaces.Services
{
    public interface ISuperuserService
    {
        Task EnsureSuperuserAsync(string fullName, string email, string password, CancellationToken cancellationToken = default);
    }
}
