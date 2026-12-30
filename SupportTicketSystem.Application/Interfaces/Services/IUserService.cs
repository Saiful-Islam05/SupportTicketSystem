using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Interfaces.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserDto> ChangeRoleAsync(Guid actorId, Guid targetUserId, UserRole newRole, CancellationToken cancellationToken = default);
}