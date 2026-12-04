
using E2E.CustomerService.Data;
using E2E.CustomerService.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your Microsoft Entra ID access token."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

// PostgreSQL Database
builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("CustomerDatabase")
    )
);

// Microsoft Entra ID Authentication
builder.Services
    .AddAuthentication("Bearer")
    .AddMicrosoftIdentityWebApi(
        builder.Configuration.GetSection("AzureAd")
    );

// Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// Development configuration
if (app.Environment.IsDevelopment())
{
    // Seed Customer Database
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<CustomerDbContext>();

    await CustomerSeeder.SeedAsync(context);

    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
