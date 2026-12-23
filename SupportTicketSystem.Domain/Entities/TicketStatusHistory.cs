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
    public class TicketStatusHistory : BaseEntity
    {
        public Guid TicketId { get; private set; }
        public Ticket Ticket { get; private set; } = null!;

        public TicketStatus OldStatus { get; private set; }
        public TicketStatus NewStatus { get; private set; }

        public Guid ChangedById { get; private set; }
        public User ChangedBy { get; private set; } = null!;

        private TicketStatusHistory()
        {
        }

        internal TicketStatusHistory(Guid ticketId, TicketStatus oldStatus, TicketStatus newStatus, Guid changedById)
        {
            TicketId = Guard.AgainstEmptyGuid(ticketId, nameof(ticketId));
            OldStatus = oldStatus;
            NewStatus = newStatus;
            ChangedById = Guard.AgainstEmptyGuid(changedById, nameof(changedById));
        }
    }
}
