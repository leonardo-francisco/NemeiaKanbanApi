using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Nemeia.Kanban.API.Extensions
{
    public sealed class BearerSecurityOperationTransformer
    : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {
            var isAnonymous = context.Description
                .ActionDescriptor
                .EndpointMetadata
                .OfType<IAllowAnonymous>()
                .Any();

            if (isAnonymous)
                return Task.CompletedTask;

            operation.Security ??= [];

            operation.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [
                        new OpenApiSecuritySchemeReference(
                            "Bearer")
                    ] = []
                });

            return Task.CompletedTask;
        }
    }
}
