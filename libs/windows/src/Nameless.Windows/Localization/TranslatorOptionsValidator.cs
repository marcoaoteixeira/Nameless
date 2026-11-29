using Microsoft.Extensions.Options;

namespace Nameless.Windows.Localization;

/// <summary>
///     Translator Options Validator
/// </summary>
public sealed class TranslatorOptionsValidator : IValidateOptions<TranslatorOptions> {
    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, TranslatorOptions options) {
        if (string.IsNullOrWhiteSpace(options.RootPath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.RootPath)} cannot be null, empty or whitespace."
            );
        }

        if (options.WatcherDebounceDelay <= TimeSpan.Zero) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.WatcherDebounceDelay)} cannot lower or equal to {TimeSpan.Zero}."
            );
        }

        return ValidateOptionsResult.Success;
    }
}