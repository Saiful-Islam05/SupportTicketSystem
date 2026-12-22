using SupportTicketSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketReply : BaseEntity
    {
        public string Message { get; private set; } = string.Empty;

        public Guid TicketId { get; private set; }
        public Ticket Ticket { get; private set; } = null!;

        public Guid SenderId { get; private set; }
        public User Sender { get; private set; } = null!;

        public ICollection<TicketAttachment> Attachments { get; private set; } = new List<TicketAttachment>();

        private TicketReply()
        {
        }

        internal TicketReply(Guid ticketId, Guid senderId, string message)
        {
            TicketId = Guard.AgainstEmptyGuid(ticketId, nameof(ticketId));
            SenderId = Guard.AgainstEmptyGuid(senderId, nameof(senderId));
            Message = Guard.AgainstNullOrWhiteSpace(message, nameof(message));
        }
    }
}
