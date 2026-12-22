using Ticket.Infrastructure;
using Ticket.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TicketService>();


builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
