using Microsoft.Extensions.Logging;

namespace Nameless.Windows.Documents.Converters;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while trying to convert document '{DocumentPath}' to '{ConvertType}'."
    )]
    internal static partial void ConvertDocumentFailure(ILogger logger, string documentPath, string convertType, Exception ex, string? tag = Me);
}
