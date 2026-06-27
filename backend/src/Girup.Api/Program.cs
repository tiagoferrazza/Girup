using System.Text;
using Girup.Api.Multitenancy;
using Girup.Application;
using Girup.Application.Common.Interfaces;
using Girup.Infrastructure;
using Girup.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --- OpenAPI / documentação ---
builder.Services.AddOpenApi();

// --- Camadas (Clean Architecture) ---
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// --- Multi-tenant: resolve o tenant a partir do JWT/Header ---
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTenant, HttpCurrentTenant>();

// --- Autenticação JWT ---
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"] ?? "dev-only-insecure-key-change-me-please-change"))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Aplica migrations no startup, com retry enquanto o banco sobe (útil no Docker).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GirupDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            db.Database.Migrate();
            break;
        }
        catch (Exception ex) when (attempt < 10)
        {
            logger.LogWarning(ex, "Banco indisponível (tentativa {Attempt}/10). Nova tentativa em 5s...", attempt);
            Thread.Sleep(TimeSpan.FromSeconds(5));
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI (interface visual) consumindo o documento OpenAPI do .NET 10.
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Girup API v1"));
}

app.UseAuthentication();
app.UseAuthorization();

// Health check simples para validar que a API está de pé.
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "Girup.Api" }))
   .WithName("Health");

app.Run();
