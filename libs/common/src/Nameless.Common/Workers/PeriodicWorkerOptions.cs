using Microsoft.Extensions.Options;
using Nameless.Configuration;

namespace Nameless.Workers;

/// <summary>
///     Worker options.
/// </summary>
[ConfigurationOptions(SectionKey, UseChildren = true)]
public record PeriodicWorkerOptions {
    /// <summary>
    ///     Gets the options configuration section key.
    /// </summary>
    public const string SectionKey = "PeriodicWorkers";

    /// <summary>
    ///     Whether the worker is enabled or not.
    /// </summary>
    public bool IsEnabled { get; init; }

    /// <summary>
    ///     Gets the execution interval.
    /// </summary>
    public TimeSpan Interval { get; init; }
}

/// <summary>
///     Periodic Worker Options Validator
/// </summary>
public sealed class PeriodicWorkerOptionsValidator : IValidateOptions<PeriodicWorkerOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, PeriodicWorkerOptions options) {
        if (options.IsEnabled && options.Interval <= TimeSpan.Zero) {
            return ValidateOptionsResult.Fail(
                $"When the worker is enabled, {nameof(options.Interval)} must be greater than {TimeSpan.Zero}"
            );
        }

        return ValidateOptionsResult.Success;
    }
}