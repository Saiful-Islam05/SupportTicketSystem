using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string? PhoneNumber { get; private set; }
        public string? ProfileImageUrl { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsActive { get; private set; } = true;

        private User()
        {
        }

        public User(string fullName, string email, string passwordHash, UserRole role)
        {
            FullName = Guard.AgainstNullOrWhiteSpace(fullName, nameof(fullName));
            Email = Guard.AgainstNullOrWhiteSpace(email, nameof(email)).ToLowerInvariant();
            PasswordHash = Guard.AgainstNullOrWhiteSpace(passwordHash, nameof(passwordHash));
            Role = role;
        }

        public void UpdateProfile(string fullName, string? phoneNumber, string? profileImageUrl)
        {
            FullName = Guard.AgainstNullOrWhiteSpace(fullName, nameof(fullName));
            PhoneNumber = phoneNumber?.Trim();
            ProfileImageUrl = profileImageUrl?.Trim();
            MarkAsUpdated();
        }

        public void ChangePassword(string newPasswordHash)
        {
            PasswordHash = Guard.AgainstNullOrWhiteSpace(newPasswordHash, nameof(newPasswordHash));
            MarkAsUpdated();
        }

        public void Activate()
        {
            IsActive = true;
            MarkAsUpdated();
        }

        public void Deactivate()
        {
            IsActive = false;
            MarkAsUpdated();
        }
    }
}
