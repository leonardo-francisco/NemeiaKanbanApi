using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nemeia.Kanban.Application.Common.Behaviors;
using System.Reflection;

namespace Nemeia.Kanban.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var assembly = Assembly.GetExecutingAssembly();

            // AutoMapper
            services.AddAutoMapper(
                cfg => { },
                assembly);

            // FluentValidation
            services.AddValidatorsFromAssembly(assembly);

            // MediatR
            services.AddMediatR(assembly);
            services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>));

            return services;
        }
    }
}
