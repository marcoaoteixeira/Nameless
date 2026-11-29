using Microsoft.Extensions.Logging;

namespace Nameless.Windows.Bootstrap;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while executing step '{StepName}'."
    )]
    internal static partial void StepFailure(ILogger logger, string stepName, Exception ex, string? tag = Me);
}