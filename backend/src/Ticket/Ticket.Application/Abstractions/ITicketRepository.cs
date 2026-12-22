
using TicketEntity = Ticket.Domain.Entities.Ticket;

namespace Ticket.Application.Abstractions;

public interface ITicketRepository
{
    Task AddAsync(TicketEntity ticket, CancellationToken cancellationToken);

    Task<TicketEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
