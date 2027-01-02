using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Interfaces.Services;

public interface ITicketService
{
    Task<TicketDto> CreateAsync(Guid customerId, CreateTicketRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketDto>> GetMyTicketsAsync(Guid customerId, CancellationToken cancellationToken = default);
}