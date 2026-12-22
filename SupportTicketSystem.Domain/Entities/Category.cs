using SupportTicketSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }

        private Category()
        {

        }

        public Category(string name, string? description = null)
        {
            Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
            Description = description?.Trim();
        }

        public void Update(string name, string? description)
        {
            Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
            Description = description?.Trim();
            MarkAsUpdated();
        }
    }
}
