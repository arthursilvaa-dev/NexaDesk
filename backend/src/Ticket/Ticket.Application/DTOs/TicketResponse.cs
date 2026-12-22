namespace Ticket.Application.DTOs;

public record TicketResponse(
    Guid Id,
    string Title,
    string Description,
    string Priority,
    string Status,
    DateTime CreatedAt,
    Guid RequesterId
);