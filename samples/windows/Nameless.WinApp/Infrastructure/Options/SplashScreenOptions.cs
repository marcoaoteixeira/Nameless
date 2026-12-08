using Microsoft.Extensions.Options;
using Nameless.Configuration;

namespace Nameless.WinApp.Infrastructure.Options;

/// <summary>
///     The Bootstrap warmup options.
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public sealed record SplashScreenOptions {
    /// <summary>
    ///     Gets the configuration section key for the options.
    /// </summary>
    public const string SectionKey = "SplashScreen";

    /// <summary>
    ///     Gets or sets the timeout.
    /// </summary>
    public TimeSpan Timeout { get; init; }
}

/// <summary>
///     Bootstrapper Options Validator
/// </summary>
public sealed class SplashScreenOptionsValidator : IValidateOptions<SplashScreenOptions> {
    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, SplashScreenOptions options) {
        if (options.Timeout <= TimeSpan.Zero) {
            return ValidateOptionsResult.Fail(
                $"When defined, {nameof(options.Timeout)} cannot be less or equal to {TimeSpan.Zero}"
            );
        }

        return ValidateOptionsResult.Success;
    }
}