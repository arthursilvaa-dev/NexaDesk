
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ticket.Infrastructure.Data;
using Ticket.Application.Abstractions;
using Ticket.Infrastructure.Repositories;

namespace Ticket.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TicketDb")
            ?? throw new InvalidOperationException(
                "A connection string 'TicketDb' não foi encontrada.");

        services.AddDbContext<TicketDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ITicketRepository, TicketRepository>();

        return services;
    }
}
