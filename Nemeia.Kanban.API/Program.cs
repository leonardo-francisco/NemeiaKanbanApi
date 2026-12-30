using Nemeia.Kanban.API.Extensions;
using Nemeia.Kanban.Application;
using Nemeia.Kanban.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddApplication(
    builder.Configuration);

builder.Services.AddInfrastructure(
    builder.Configuration);

builder.Services.AddApi(
    builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
// Exception Handling
app.UseExceptionHandler();
app.UseStatusCodePages();

// HTTPS
app.UseHttpsRedirection();

// Routing
app.UseRouting();

// CORS
app.UseCors(Nemeia.Kanban.API.Extensions.DependencyInjection.CorsPolicy);

// Rate Limiting
app.UseRateLimiter();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// OpenAPI & Scalar

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi()
        .AllowAnonymous();

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Nemeia.Kanban API");

        options.WithTheme(ScalarTheme.Moon);
    })
    .AllowAnonymous();
}


app.MapControllers();

app.Run();
