using Microsoft.Extensions.Logging;

namespace Nameless.Windows.Documents.Readers;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while trying to retrieve document '{DocumentPath}' content."
    )]
    internal static partial void GetDocumentContentFailure(ILogger logger, string documentPath, Exception ex, string? tag = Me);
}
