
namespace Ticket.Application.DTOs;

public record CreateTicketInput(
    string Title,
    string Description,
    int Priority,
    Guid RequesterId
);
