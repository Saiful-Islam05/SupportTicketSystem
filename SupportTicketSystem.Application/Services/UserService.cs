using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Application.Exceptions;
using SupportTicketSystem.Application.Interfaces.Repositories;
using SupportTicketSystem.Application.Interfaces.Services;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Domain.Exceptions;

namespace SupportTicketSystem.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _users.GetAllAsync(cancellationToken);

        return users
            .OrderBy(u => u.FullName)
            .Select(UserDto.FromUser)
            .ToList();
    }

    public async Task<UserDto> ChangeRoleAsync(
        Guid actorId,
        Guid targetUserId,
        UserRole newRole,
        CancellationToken cancellationToken = default)
    {
        if (actorId == targetUserId)
            throw new DomainException("You cannot change your own role.");

        var user = await _users.GetByIdAsync(targetUserId, cancellationToken)
                   ?? throw new NotFoundException("User not found.");

        user.ChangeRole(newRole);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return UserDto.FromUser(user);
    }
}