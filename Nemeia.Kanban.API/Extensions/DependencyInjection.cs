using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Nemeia.Kanban.API.ExceptionHandlers;
using Nemeia.Kanban.API.Services;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Domain.Users.Interfaces;
using Nemeia.Kanban.Infrastructure.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Threading.RateLimiting;

namespace Nemeia.Kanban.API.Extensions
{
    public static class DependencyInjection
    {
        public const string CorsPolicy = "AngularClient";

        public static IServiceCollection AddApi(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllers();

            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<
                    BearerSecuritySchemeTransformer>();

                options.AddOperationTransformer<
                    BearerSecurityOperationTransformer>();
            });

            services.AddProblemDetails();

            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddHttpContextAccessor();

            services.AddScoped<
                ICurrentUserService,
                CurrentUserService>();

            services.AddJwtAuthentication(configuration);

            services.AddCorsConfiguration(configuration);

            services.AddRateLimitingConfiguration();

            return services;
        }

        private static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtSettings = configuration
                .GetSection(JwtSettings.SectionName)
                .Get<JwtSettings>()
                ?? throw new InvalidOperationException(
                    "JWT settings were not configured.");

            if (Encoding.UTF8.GetByteCount(
                jwtSettings.SecretKey) < 32)
            {
                throw new InvalidOperationException(
                    "Invalid JWT secret key.");
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.IncludeErrorDetails = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidIssuer = jwtSettings.Issuer,

                        ValidateAudience = true,

                        ValidAudience = jwtSettings.Audience,

                        ValidateLifetime = true,

                        RequireExpirationTime = true,

                        RequireSignedTokens = true,

                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtSettings.SecretKey)),

                        ValidAlgorithms =
                        [
                            SecurityAlgorithms.HmacSha256
                        ],

                        NameClaimType =
                            JwtRegisteredClaimNames.Name,

                        ClockSkew = TimeSpan.Zero
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var subject = context.Principal?
                            .FindFirst(JwtRegisteredClaimNames.Sub)?
                            .Value;

                        if (!Guid.TryParse(subject, out var userId) ||
                            userId == Guid.Empty)
                        {
                            context.Fail("Invalid user identifier.");
                            return;
                        }

                        var repository = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IUserRepository>();

                        var user = await repository.GetByIdAsync(
                            userId,
                            context.HttpContext.RequestAborted);

                        if (user is null || !user.IsActive)
                        {
                            context.Fail("Invalid user account.");
                        }
                    }
                };
            });

            services.AddAuthorization(options =>
            {
                options.FallbackPolicy =
                    new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
            });

            return services;
        }

        private static IServiceCollection AddCorsConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var origins = configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>() ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicy, policy =>
                {
                    policy
                        .WithOrigins(origins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            return services;
        }

        private static IServiceCollection AddRateLimitingConfiguration(
            this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                options.AddPolicy("auth", context =>
                {
                    var ipAddress = context.Connection
                        .RemoteIpAddress?.ToString()
                        ?? "unknown";

                    return RateLimitPartition
                        .GetFixedWindowLimiter(
                            partitionKey: ipAddress,
                            factory: _ =>
                                new FixedWindowRateLimiterOptions
                                {
                                    PermitLimit = 10,
                                    Window = TimeSpan.FromMinutes(1),
                                    QueueLimit = 0,
                                    AutoReplenishment = true
                                });
                });
            });

            return services;
        }
    }
}
