using Ticket.Application.Abstractions;
using Ticket.Application.DTOs;
using Ticket.Domain.Enums;
using TicketEntity = Ticket.Domain.Entities.Ticket;

namespace Ticket.Application.Services;

public class TicketService
{
    private readonly ITicketRepository _repository;

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    public async Task<TicketResponse> CreateAsync(
        CreateTicketInput input,
        CancellationToken cancellationToken)
    {
        var ticket = new TicketEntity(
            input.Title,
            input.Description,
            (TicketPriority)input.Priority,
            input.RequesterId
        );

        await _repository.AddAsync(ticket, cancellationToken);

        return MapToResponse(ticket);
    }

    public async Task<TicketResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(
            id,
            cancellationToken
        );

        if (ticket is null)
        {
            return null;
        }

        return MapToResponse(ticket);
    }

    private static TicketResponse MapToResponse(TicketEntity ticket)
    {
        return new TicketResponse(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Priority.ToString(),
            ticket.Status.ToString(),
            ticket.CreatedAt,
            ticket.RequesterId
        );
    }
}