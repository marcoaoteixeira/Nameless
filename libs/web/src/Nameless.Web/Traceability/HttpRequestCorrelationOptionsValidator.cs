using Microsoft.Extensions.Options;

namespace Nameless.Web.Traceability;

/// <summary>
///     HTTP Request Correlation Options Validator
/// </summary>
public sealed class HttpRequestCorrelationOptionsValidator : IValidateOptions<HttpRequestCorrelationOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, HttpRequestCorrelationOptions options) {
        if (string.IsNullOrWhiteSpace(options.HeaderKey)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.HeaderKey)} cannot be null, empty or whitespace."
            );
        }

        return ValidateOptionsResult.Success;
    }
}