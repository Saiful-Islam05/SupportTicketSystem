using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
}