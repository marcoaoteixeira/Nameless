using Microsoft.Extensions.Logging;

namespace Nameless.Application;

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
        message: "[{Tag}] Unable to set '{ApplicationDataPath}' as application data directory."
    )]
    internal static partial void SetApplicationDataDirectoryFailure(ILogger logger, string applicationDataPath, Exception? ex = null, string? tag = Me);
}