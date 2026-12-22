
using Microsoft.EntityFrameworkCore;
using Ticket.Application.Abstractions;
using TicketEntity = Ticket.Domain.Entities.Ticket;
using Ticket.Infrastructure.Data;

namespace Ticket.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly TicketDbContext _context;

    public TicketRepository(TicketDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        TicketEntity ticket,
        CancellationToken cancellationToken)
    {
        await _context.Tickets.AddAsync(ticket, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<TicketEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Tickets
            .FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
    }
}
