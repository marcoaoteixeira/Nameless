using Microsoft.Extensions.Logging;

namespace Nameless.Windows.Localization.Json;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unable to read translation file '{Path}'."
    )]
    internal static partial void TranslationFileReadFailure(ILogger logger, string path, Exception ex, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Translation root path '{RootPath}' does not exist; hot-reload is disabled."
    )]
    internal static partial void RootPathUnavailable(ILogger logger, string rootPath, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Translation file watcher for '{RootPath}' reported an error; hot-reload may stop receiving updates.."
    )]
    internal static partial void WatchRootPathFailure(ILogger logger, string rootPath, Exception ex, string? tag = Me);
}
