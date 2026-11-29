using Microsoft.Extensions.Options;

namespace Nameless.Windows.Bootstrap;

/// <summary>
///     Bootstrapper Options Validator
/// </summary>
public sealed class BootstrapperOptionsValidator : IValidateOptions<BootstrapperOptions> {
    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, BootstrapperOptions options) {
        if (options.Timeout.HasValue && options.Timeout.Value < TimeSpan.Zero) {
            return ValidateOptionsResult.Fail(
                $"When defined, {nameof(options.Timeout)} cannot be less than {TimeSpan.Zero}"
            );
        }

        return ValidateOptionsResult.Success;
    }
}