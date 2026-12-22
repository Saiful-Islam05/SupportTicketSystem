using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketAssignment : BaseEntity
    {
        public Guid TicketId { get; private set; }
        public Ticket Ticket { get; private set; } = null!;

        public Guid AgentId { get; private set; }
        public User Agent { get; private set; } = null!;

        public Guid AssignedById { get; private set; }
        public User AssignedBy { get; private set; } = null!;

        public AssignmentStatus Status { get; private set; } = AssignmentStatus.Pending;
        public string? RejectionReason { get; private set; }
        public DateTime AssignedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; private set; }

        private TicketAssignment()
        {
        }

        internal TicketAssignment(Guid ticketId, Guid agentId, Guid assignedById)
        {
            TicketId = Guard.AgainstEmptyGuid(ticketId, nameof(ticketId));
            AgentId = Guard.AgainstEmptyGuid(agentId, nameof(agentId));
            AssignedById = Guard.AgainstEmptyGuid(assignedById, nameof(assignedById));
        }

        internal void Accept()
        {
            EnsurePending();
            Status = AssignmentStatus.Accepted;
            RespondedAt = DateTime.UtcNow;
            MarkAsUpdated();
        }

        internal void Reject(string? reason)
        {
            EnsurePending();
            Status = AssignmentStatus.Rejected;
            RejectionReason = reason?.Trim();
            RespondedAt = DateTime.UtcNow;
            MarkAsUpdated();
        }

        internal void MarkAsReassigned()
        {
            Status = AssignmentStatus.Reassigned;
            MarkAsUpdated();
        }

        private void EnsurePending()
        {
            if (Status != AssignmentStatus.Pending)
                throw new DomainException("Only a pending assignment can be accepted or rejected.");
        }
    }
}
