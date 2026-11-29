using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace Nameless.Web.ErrorHandling;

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
        message: "[{Tag}] Unhandled error captured by GlobalExceptionHandler: {Message}"
    )]
    internal static partial void Capture(ILogger logger, string message, Exception? ex = null, string? tag = Me);
}