using Microsoft.Extensions.Logging;

namespace Nameless.EntityFrameworkCore;

/// <summary>
///     Class provides a container for logging delegates, this approach provides the
///     best performance by eliminating boxing, temporary allocations, and message
///     template parsing at runtime.
///     See <a href="https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/high-performance-logging">High-Performance Logging .NET</a>
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while executing seeder '{DatabaseSeederName}'."
    )]
    internal static partial void ExecutionFailure(ILogger logger, string databaseSeederName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Missing resource file '{ResourceFilePath}'."
    )]
    internal static partial void MissingResourceFile(ILogger logger, string resourceFilePath, Exception? ex = null, string? tag = Me);


    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Resource file '{ResourceFilePath}' is empty."
    )]
    internal static partial void EmptyResourceFile(ILogger logger, string resourceFilePath, Exception? ex = null, string? tag = Me);
}