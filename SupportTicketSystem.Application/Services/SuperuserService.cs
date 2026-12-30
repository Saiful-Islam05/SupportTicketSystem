using SupportTicketSystem.Application.Common;
using SupportTicketSystem.Application.Exceptions;
using SupportTicketSystem.Application.Interfaces.Repositories;
using SupportTicketSystem.Application.Interfaces.Services;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Services;

public class SuperuserService : ISuperuserService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public SuperuserService(IUserRepository users, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _users = users;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task EnsureSuperuserAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        // Already created before? Then do nothing.
        if (await _users.AnyWithRoleAsync(UserRole.Superuser, cancellationToken))
            return;

        PasswordRules.EnsureValid(password);

        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (await _users.EmailExistsAsync(normalizedEmail, cancellationToken))
            throw new ConflictException("A user with the superuser email already exists.");

        var superuser = new User(fullName, normalizedEmail, _passwordHasher.Hash(password), UserRole.Superuser);

        await _users.AddAsync(superuser, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}