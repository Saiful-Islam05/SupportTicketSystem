using SupportTicketSystem.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.Common
{
    public static class PasswordRules
    {
        public const int MinLength = 8;

        public static void EnsureValid(string? password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < MinLength)
                throw new DomainException($"Password must be at least {MinLength} characters.");
        }
    }
}
