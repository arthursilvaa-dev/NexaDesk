
using Microsoft.EntityFrameworkCore;
using TicketEntity = Ticket.Domain.Entities.Ticket;
using Ticket.Infrastructure.Configurations;

namespace Ticket.Infrastructure.Data;

public class TicketDbContext : DbContext
{
    public TicketDbContext(DbContextOptions<TicketDbContext> options)
        : base(options)
    {
    }

    public DbSet<TicketEntity> Tickets => Set<TicketEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TicketConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
