using Microsoft.Extensions.Options;

namespace Nameless.Application;

/// <summary>
///     Application Context Options Validator
/// </summary>
public class ApplicationContextOptionsValidator : IValidateOptions<ApplicationContextOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, ApplicationContextOptions options) {
        if (string.IsNullOrWhiteSpace(options.ApplicationName)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.ApplicationName)} cannot be null, empty or whitespace."
            );
        }

        return ValidateOptionsResult.Success;
    }
}