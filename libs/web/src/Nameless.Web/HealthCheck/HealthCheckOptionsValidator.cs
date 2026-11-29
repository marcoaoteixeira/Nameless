using Microsoft.Extensions.Options;

namespace Nameless.Web.HealthCheck;

/// <summary>
///     Health Check Options Validator
/// </summary>
public sealed class HealthCheckOptionsValidator : IValidateOptions<HealthCheckOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, HealthCheckOptions options) {
        if (string.IsNullOrWhiteSpace(options.LivenessPath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.LivenessPath)} cannot be null, empty or whitespace."
            );
        }

        if (string.IsNullOrWhiteSpace(options.ReadinessPath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.ReadinessPath)} cannot be null, empty or whitespace."
            );
        }

        return ValidateOptionsResult.Success;
    }
}