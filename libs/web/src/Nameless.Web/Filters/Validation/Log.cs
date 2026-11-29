using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace Nameless.Web.Filters.Validation;

/// <summary>
///     Class provides a container for logging delegates, this approach provides the
///     best performance by eliminating boxing, temporary allocations, and message
///     template parsing at runtime.
///     See <a href="https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/high-performance-logging">High-Performance Logging .NET</a>
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Unable to resolve validation service. Verify if the service was correctly registered."
    )]
    internal static partial void ServiceUnavailable(ILogger logger, Exception? ex = null, string? tag = Me);
}