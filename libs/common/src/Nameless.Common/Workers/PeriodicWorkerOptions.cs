using Nameless.Configuration;

namespace Nameless.Workers;

/// <summary>
///     Worker options.
/// </summary>
[ConfigurationSectionKey("PeriodicWorkers")]
public record PeriodicWorkerOptions {
    /// <summary>
    ///     Whether the worker is enabled or not.
    /// </summary>
    public bool IsEnabled { get; init; }

    /// <summary>
    ///     Gets the execution interval.
    /// </summary>
    public TimeSpan Interval { get; init; }

    /// <summary>
    ///     Validates the current instance of <see cref="PeriodicWorkerOptions"/>
    ///     class.
    /// </summary>
    /// <returns>
    ///     The current instance of <see cref="PeriodicWorkerOptions"/> class.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    ///     When worker is enabled but <see cref="Interval"/> is less than
    ///     or equal to <c>TimeSpan.Zero</c>.
    /// </exception>
    internal PeriodicWorkerOptions Validate() {
        if (IsEnabled && Interval <= TimeSpan.Zero) {
            throw new InvalidOperationException(
                $"When the worker is enabled, {nameof(Interval)} must be greater than {TimeSpan.Zero}"
            );
        }

        return this;
    }
}