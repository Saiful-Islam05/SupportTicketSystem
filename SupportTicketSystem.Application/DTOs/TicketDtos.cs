using System.ComponentModel.DataAnnotations;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.DTOs;

public class CreateTicketRequest
{
    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    [Required]
    public Guid CategoryId { get; init; }

    public TicketPriority Priority { get; init; } = TicketPriority.Medium;
}

public record TicketDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    Guid CategoryId,
    string CategoryName,
    DateTime CreatedAt)
{
    public static TicketDto FromTicket(Ticket ticket, string categoryName) =>
        new(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Status.ToString(),
            ticket.Priority.ToString(),
            ticket.CategoryId,
            categoryName,
            ticket.CreatedAt);
}