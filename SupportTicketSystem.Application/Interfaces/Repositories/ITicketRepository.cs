using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces.Repositories;

public interface ITicketRepository : IRepository<Ticket>
{
    Task<IReadOnlyList<Ticket>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
}