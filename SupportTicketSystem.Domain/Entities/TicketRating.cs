using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketRating : BaseEntity
    {
        public int Rating { get; private set; }
        public string? Feedback { get; private set; }

        public Guid TicketId { get; private set; }
        public Ticket Ticket { get; private set; } = null!;

        public Guid CustomerId { get; private set; }
        public User Customer { get; private set; } = null!;

        private TicketRating()
        {
        }

        internal TicketRating(Guid ticketId, Guid customerId, int rating, string? feedback)
        {
            if (rating is < 1 or > 5)
                throw new DomainException("Rating must be between 1 and 5.");

            TicketId = Guard.AgainstEmptyGuid(ticketId, nameof(ticketId));
            CustomerId = Guard.AgainstEmptyGuid(customerId, nameof(customerId));
            Rating = rating;
            Feedback = feedback?.Trim();
        }
    }
}
