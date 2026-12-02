
using Azure.Messaging.ServiceBus;
using E2E.ProductService.Data;
using E2E.ProductService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// PostgreSQL Database
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("ProductDatabase")
    )
);

// Azure Service Bus Client
builder.Services.AddSingleton(serviceProvider =>
{
    var configuration = serviceProvider
        .GetRequiredService<IConfiguration>();

    return new ServiceBusClient(
        configuration["ServiceBus:ConnectionString"]);
});

// Azure Service Bus Message Consumer
builder.Services.AddHostedService<OrderMessageConsumer>();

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
