using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Nameless.Contracts;

namespace Nameless.Web.OpenApi;

/// <summary>
///     OAuth (Open API) Operation Transformer.
///     Adds security requirement to operations that require authorization
///     (<see cref="IAuthorizeData"/>) and do not allow anonymous access
///     (<see cref="IAllowAnonymous"/>).
/// </summary>
public class OAuthOperationTransformer : IOpenApiOperationTransformer {
    /// <inheritdoc />
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken) {
        Throws.When.Null(operation);
        Throws.When.Null(context);

        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        if (!metadata.OfType<IAuthorizeData>().Any() || metadata.OfType<IAllowAnonymous>().Any()) {
            return Task.CompletedTask;
        }

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement {
            [new OpenApiSecuritySchemeReference(
                OAuthDocumentTransformer.SecuritySchemeName,
                context.Document
            )] = []
        });

        return Task.CompletedTask;
    }
}