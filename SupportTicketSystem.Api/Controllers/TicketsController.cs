using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Api.Extensions;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Application.Interfaces.Services;

namespace SupportTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.CreateAsync(User.GetUserId(), request, cancellationToken);
        return Created($"/api/Tickets/{ticket.Id}", ticket);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyTickets(CancellationToken cancellationToken)
        => Ok(await _ticketService.GetMyTicketsAsync(User.GetUserId(), cancellationToken));
}