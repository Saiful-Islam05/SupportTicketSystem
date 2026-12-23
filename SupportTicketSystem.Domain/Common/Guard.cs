using SupportTicketSystem.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Common
{
    public static class Guard
    {
        public static string AgainstNullOrWhiteSpace(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException($"{fieldName} is required.");

            return value.Trim();
        }

        public static Guid AgainstEmptyGuid(Guid value, string fieldName)
        {
            if (value == Guid.Empty)
                throw new DomainException($"{fieldName} is required.");

            return value;
        }
    }
}
