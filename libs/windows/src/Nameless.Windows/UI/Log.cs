using Microsoft.Extensions.Logging;

namespace Nameless.Windows.UI;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unable to resolve window object for '{WindowType}'. Check if the window type was properly registered in the dependency container."
    )]
    internal static partial void UnableResolveWindowObject(ILogger logger, Type windowType, Exception ex, string? tag = Me);
}