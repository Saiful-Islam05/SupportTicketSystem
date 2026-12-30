using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.DTOs;

public record CategoryDto(Guid Id, string Name, string? Description)
{
    public static CategoryDto FromCategory(Category category) =>
        new(category.Id, category.Name, category.Description);
}