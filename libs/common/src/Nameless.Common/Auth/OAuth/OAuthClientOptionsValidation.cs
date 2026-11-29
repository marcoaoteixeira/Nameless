using Microsoft.Extensions.Options;

namespace Nameless.Auth.OAuth;

/// <summary>
///     OAuth Client Options Validation
/// </summary>
public class OAuthClientOptionsValidation : IValidateOptions<OAuthClientOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, OAuthClientOptions options) {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (options.TokenEndpoint is null) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.TokenEndpoint)} must be provided."
            );
        }

        if (!options.TokenEndpoint.IsAbsoluteUri) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.TokenEndpoint)} must be an absolute URI."
            );
        }

        // The client secret and the tokens travel through this endpoint; plain HTTP
        // only makes sense in local development.
        if (options.TokenEndpoint.Scheme != Uri.UriSchemeHttps && !options.TokenEndpoint.IsLoopback) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.TokenEndpoint)} must use HTTPS (HTTP is only allowed for loopback addresses)."
            );
        }

        if (string.IsNullOrWhiteSpace(options.ClientId)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.ClientId)} is required."
            );
        }

        if (options.ClientAuthentication != ClientAuthenticationType.None && string.IsNullOrEmpty(options.ClientSecret)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.ClientSecret)} is required unless {nameof(options.ClientAuthentication)} is {nameof(ClientAuthenticationType.None)}."
            );
        }

        return ValidateOptionsResult.Success;
    }
}