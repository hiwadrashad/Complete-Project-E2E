using E2E.OrderService.Data;
using E2E.OrderService.Services;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("OrderDatabase")
    )
);

// Azure Service Bus
builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration[
        "ServiceBus:ConnectionString"];

    return new ServiceBusClient(connectionString);
});

builder.Services.AddScoped<IOrderMessageSender, OrderMessageSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();