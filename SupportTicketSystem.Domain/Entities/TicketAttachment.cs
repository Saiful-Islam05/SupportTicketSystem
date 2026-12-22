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
    public class TicketAttachment : BaseEntity
    {
        public string FileName { get; private set; } = string.Empty;
        public string FilePath { get; private set; } = string.Empty;
        public string ContentType { get; private set; } = string.Empty;
        public long FileSize { get; private set; }

        public Guid TicketId { get; private set; }
        public Ticket Ticket { get; private set; } = null!;

        public Guid? ReplyId { get; private set; }
        public TicketReply? Reply { get; private set; }

        public Guid UploadedById { get; private set; }
        public User UploadedBy { get; private set; } = null!;

        private TicketAttachment()
        {
        }

        internal TicketAttachment(
            Guid ticketId,
            string fileName,
            string filePath,
            string contentType,
            long fileSize,
            Guid uploadedById,
            Guid? replyId = null)
        {
            if (fileSize <= 0)
                throw new DomainException("File size must be greater than zero.");

            TicketId = Guard.AgainstEmptyGuid(ticketId, nameof(ticketId));
            FileName = Guard.AgainstNullOrWhiteSpace(fileName, nameof(fileName));
            FilePath = Guard.AgainstNullOrWhiteSpace(filePath, nameof(filePath));
            ContentType = Guard.AgainstNullOrWhiteSpace(contentType, nameof(contentType));
            FileSize = fileSize;
            UploadedById = Guard.AgainstEmptyGuid(uploadedById, nameof(uploadedById));
            ReplyId = replyId;
        }
    }
}
