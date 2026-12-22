using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        private readonly List<TicketAssignment> _assignments = new();
        private readonly List<TicketReply> _replies = new();
        private readonly List<TicketAttachment> _attachments = new();
        private readonly List<TicketStatusHistory> _statusHistories = new();

        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public TicketStatus Status { get; private set; } = TicketStatus.Open;
        public TicketPriority Priority { get; private set; } = TicketPriority.Medium;
        public DateTime? ResolvedAt { get; private set; }

        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        public Guid CustomerId { get; private set; }
        public User Customer { get; private set; } = null!;

        public Guid? CurrentAgentId { get; private set; }
        public User? CurrentAgent { get; private set; }

        public TicketRating? Rating { get; private set; }

        public IReadOnlyCollection<TicketAssignment> Assignments => _assignments.AsReadOnly();
        public IReadOnlyCollection<TicketReply> Replies => _replies.AsReadOnly();
        public IReadOnlyCollection<TicketAttachment> Attachments => _attachments.AsReadOnly();
        public IReadOnlyCollection<TicketStatusHistory> StatusHistories => _statusHistories.AsReadOnly();

        private Ticket()
        {
        }

        public Ticket(
            string title,
            string description,
            Guid categoryId,
            Guid customerId,
            TicketPriority priority = TicketPriority.Medium)
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
            Description = Guard.AgainstNullOrWhiteSpace(description, nameof(description));
            CategoryId = Guard.AgainstEmptyGuid(categoryId, nameof(categoryId));
            CustomerId = Guard.AgainstEmptyGuid(customerId, nameof(customerId));
            Priority = priority;
        }

        // ---------- Status ----------

        public void ChangeStatus(TicketStatus newStatus, Guid changedById)
        {
            if (newStatus == TicketStatus.Cancelled)
                throw new DomainException("Use Cancel() to cancel a ticket.");

            if (Status is TicketStatus.Closed or TicketStatus.Cancelled)
                throw new DomainException($"This ticket is {Status}. Its status cannot be changed.");

            SetStatus(newStatus, changedById);
        }

        public void Cancel(Guid customerId)
        {
            if (customerId != CustomerId)
                throw new DomainException("Only the ticket owner can cancel this ticket.");

            if (Status is TicketStatus.Resolved or TicketStatus.Closed or TicketStatus.Cancelled)
                throw new DomainException($"A {Status} ticket cannot be cancelled.");

            SetStatus(TicketStatus.Cancelled, customerId);
        }

        // ---------- Priority ----------

        public void ChangePriority(TicketPriority priority)
        {
            EnsureNotFinished();
            Priority = priority;
            MarkAsUpdated();
        }

        // ---------- Assignment ----------

        public TicketAssignment AssignToAgent(Guid agentId, Guid assignedById)
        {
            EnsureNotFinished();

            foreach (var assignment in _assignments.Where(a => a.Status is AssignmentStatus.Pending or AssignmentStatus.Accepted))
                assignment.MarkAsReassigned();

            var newAssignment = new TicketAssignment(Id, agentId, assignedById);
            _assignments.Add(newAssignment);
            CurrentAgentId = agentId;
            MarkAsUpdated();

            return newAssignment;
        }

        public TicketAssignment Reassign(Guid fromAgentId, Guid toAgentId)
        {
            if (CurrentAgentId != fromAgentId)
                throw new DomainException("Only the currently assigned agent can reassign this ticket.");

            return AssignToAgent(toAgentId, fromAgentId);
        }

        public void AcceptAssignment(Guid agentId)
        {
            GetPendingAssignment(agentId).Accept();

            if (Status == TicketStatus.Open)
                SetStatus(TicketStatus.InProgress, agentId);
            else
                MarkAsUpdated();
        }

        public void RejectAssignment(Guid agentId, string? reason = null)
        {
            GetPendingAssignment(agentId).Reject(reason);
            CurrentAgentId = null;
            MarkAsUpdated();
        }

        // ---------- Reply & Attachment ----------

        public TicketReply AddReply(Guid senderId, string message)
        {
            if (Status is TicketStatus.Closed or TicketStatus.Cancelled)
                throw new DomainException($"Cannot reply to a {Status} ticket.");

            var reply = new TicketReply(Id, senderId, message);
            _replies.Add(reply);
            MarkAsUpdated();

            return reply;
        }

        public TicketAttachment AddAttachment(
            string fileName,
            string filePath,
            string contentType,
            long fileSize,
            Guid uploadedById,
            Guid? replyId = null)
        {
            var attachment = new TicketAttachment(Id, fileName, filePath, contentType, fileSize, uploadedById, replyId);
            _attachments.Add(attachment);
            MarkAsUpdated();

            return attachment;
        }

        // ---------- Rating ----------

        public TicketRating Rate(Guid customerId, int rating, string? feedback = null)
        {
            if (customerId != CustomerId)
                throw new DomainException("Only the ticket owner can rate this ticket.");

            if (Status is not (TicketStatus.Resolved or TicketStatus.Closed))
                throw new DomainException("A ticket can be rated only after it is resolved.");

            if (Rating is not null)
                throw new DomainException("This ticket is already rated.");

            Rating = new TicketRating(Id, customerId, rating, feedback);
            MarkAsUpdated();

            return Rating;
        }

        // ---------- Private helpers ----------

        private void SetStatus(TicketStatus newStatus, Guid changedById)
        {
            if (Status == newStatus)
                return;

            _statusHistories.Add(new TicketStatusHistory(Id, Status, newStatus, changedById));
            Status = newStatus;

            if (newStatus == TicketStatus.Resolved)
                ResolvedAt = DateTime.UtcNow;
            else if (newStatus is TicketStatus.Open or TicketStatus.InProgress)
                ResolvedAt = null;

            MarkAsUpdated();
        }

        private void EnsureNotFinished()
        {
            if (Status is TicketStatus.Resolved or TicketStatus.Closed or TicketStatus.Cancelled)
                throw new DomainException($"This ticket is {Status}. No further changes are allowed.");
        }

        private TicketAssignment GetPendingAssignment(Guid agentId)
        {
            return _assignments.LastOrDefault(a => a.AgentId == agentId && a.Status == AssignmentStatus.Pending)
                   ?? throw new DomainException("No pending assignment found for this agent.");
        }
    }
}
