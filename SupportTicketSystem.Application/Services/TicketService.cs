using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Application.Exceptions;
using SupportTicketSystem.Application.Interfaces.Repositories;
using SupportTicketSystem.Application.Interfaces.Services;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Exceptions;

namespace SupportTicketSystem.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _tickets;
    private readonly IRepository<Category> _categories;
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(
        ITicketRepository tickets,
        IRepository<Category> categories,
        IUnitOfWork unitOfWork)
    {
        _tickets = tickets;
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public async Task<TicketDto> CreateAsync(
        Guid customerId,
        CreateTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(request.Priority))
            throw new DomainException("Invalid priority.");

        var category = await _categories.GetByIdAsync(request.CategoryId, cancellationToken)
                       ?? throw new NotFoundException("Category not found.");

       
        var ticket = new Ticket(request.Title, request.Description, category.Id, customerId, request.Priority);

        await _tickets.AddAsync(ticket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return TicketDto.FromTicket(ticket, category.Name);
    }

    public async Task<IReadOnlyList<TicketDto>> GetMyTicketsAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var tickets = await _tickets.GetByCustomerIdAsync(customerId, cancellationToken);
        var categories = await _categories.GetAllAsync(cancellationToken);
        var categoryNames = categories.ToDictionary(c => c.Id, c => c.Name);

        return tickets
            .Select(t => TicketDto.FromTicket(t, categoryNames.GetValueOrDefault(t.CategoryId, "Unknown")))
            .ToList();
    }
}