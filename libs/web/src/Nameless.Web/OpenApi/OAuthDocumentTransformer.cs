using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Nameless.Auth.OAuth;

namespace Nameless.Web.OpenApi;

/// <summary>
///     OAuth (Open API) Document Transformer
/// </summary>
public class OAuthDocumentTransformer : IOpenApiDocumentTransformer {
    /// <summary>
    ///     Gets the security scheme name used by the document transformer.
    /// </summary>
    public const string SecuritySchemeName = "OAuth";

    /// <inheritdoc />
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken) {
        var options = context.ApplicationServices.GetRequiredService<IOptions<OAuthClientOptions>>().Value;

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[SecuritySchemeName] = new OpenApiSecurityScheme {
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows {
                ClientCredentials = new OpenApiOAuthFlow {
                    TokenUrl = options.TokenEndpoint,
                    Scopes = new Dictionary<string, string>()
                }
            }
        };

        return Task.CompletedTask;
    }
}