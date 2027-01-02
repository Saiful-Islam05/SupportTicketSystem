using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.DTOs;

public class ChangeRoleRequest
{
    public UserRole Role { get; init; }
}