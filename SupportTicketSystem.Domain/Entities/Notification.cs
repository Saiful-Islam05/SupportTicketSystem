using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public NotificationType Type { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public bool IsRead { get; private set; }

        public Guid UserId { get; private set; }
        public User User { get; private set; } = null!;

        public Guid TicketId { get; private set; }
        public Ticket Ticket { get; private set; } = null!;

        private Notification()
        {
        }

        public Notification(Guid userId, Guid ticketId, NotificationType type, string message)
        {
            UserId = Guard.AgainstEmptyGuid(userId, nameof(userId));
            TicketId = Guard.AgainstEmptyGuid(ticketId, nameof(ticketId));
            Type = type;
            Message = Guard.AgainstNullOrWhiteSpace(message, nameof(message));
        }

        public void MarkAsRead()
        {
            IsRead = true;
            MarkAsUpdated();
        }
    }
}
