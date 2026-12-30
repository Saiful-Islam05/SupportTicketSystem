using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Application.Interfaces.Repositories;
using SupportTicketSystem.Application.Interfaces.Services;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categories;

    public CategoryService(IRepository<Category> categories)
    {
        _categories = categories;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categories.GetAllAsync(cancellationToken);

        return categories
            .OrderBy(c => c.Name)
            .Select(CategoryDto.FromCategory)
            .ToList();
    }
}