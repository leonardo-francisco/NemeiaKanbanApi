using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;
using Nemeia.Kanban.Domain.Users.Interfaces;
using Nemeia.Kanban.Infrastructure.Context;
using Nemeia.Kanban.Infrastructure.Persistence;
using Nemeia.Kanban.Infrastructure.Repositories;
using Nemeia.Kanban.Infrastructure.Security;
using System.Text;

namespace Nemeia.Kanban.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString(
                    "DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection was not configured.");

            // DbContext

            services.AddDbContext<KanbanDbContext>(options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly(
                            typeof(KanbanDbContext)
                                .Assembly.GetName().Name);

                        sqlOptions.MigrationsHistoryTable(
                            "__EFMigrationsHistory",
                            "kanban");

                        sqlOptions.CommandTimeout(30);

                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 3);
                    });
            });

            // Repositories

            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IBoardRepository, BoardRepository>();

            // Unit of Work

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // JWT Settings

            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection(JwtSettings.SectionName))
                .Validate(settings =>
                    Encoding.UTF8.GetByteCount(settings.SecretKey) >= 32,
                    "JWT secret must contain at least 32 bytes.")
                .Validate(settings =>
                    !string.IsNullOrWhiteSpace(settings.Issuer),
                    "JWT issuer is required.")
                .Validate(settings =>
                    !string.IsNullOrWhiteSpace(settings.Audience),
                    "JWT audience is required.")
                .Validate(settings =>
                    settings.ExpirationInMinutes > 0,
                    "JWT expiration must be greater than zero.")
                .ValidateOnStart();

            // Security Services

            services.AddScoped<IPasswordHasher, PasswordHasher>();

            services.AddScoped<IJwtTokenService, JwtTokenService>();

            return services;
        }
    }
}
