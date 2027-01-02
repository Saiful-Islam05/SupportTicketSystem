using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Api.Extensions;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Application.Interfaces.Services;

namespace SupportTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Superuser,Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await _userService.GetAllAsync(cancellationToken));

    [HttpPut("{id:guid}/role")]
    [Authorize(Roles = "Superuser")]
    public async Task<IActionResult> ChangeRole(Guid id, ChangeRoleRequest request, CancellationToken cancellationToken)
    {
        var updated = await _userService.ChangeRoleAsync(User.GetUserId(), id, request.Role, cancellationToken);
        return Ok(updated);
    }
}