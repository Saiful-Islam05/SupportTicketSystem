using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Domain.Exceptions;

namespace SupportTicketSystem.Domain.Entities;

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

    public void ChangeRole(UserRole newRole)
    {
        if (!Enum.IsDefined(newRole))
            throw new DomainException("Invalid role.");

        if (Role == UserRole.Superuser)
            throw new DomainException("The role of a Superuser cannot be changed.");

        if (newRole == UserRole.Superuser)
            throw new DomainException("The Superuser role cannot be assigned to another user.");

        if (Role == newRole)
            return;

        Role = newRole;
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