using Microsoft.Extensions.Logging;

namespace Nameless.Windows.AppConfiguration;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Operation canceled unexpectedly."
    )]
    internal static partial void OperationCanceled(ILogger logger, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unable to deserialize value for '{PropertyName}'."
    )]
    internal static partial void UnableDeserializeProperty(ILogger logger, string propertyName, Exception ex, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while trying to save the application configuration."
    )]
    internal static partial void SaveAppConfigurationFailure(ILogger logger, Exception ex, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unable to deserialize application configuration from JSON object."
    )]
    internal static partial void AppConfigurationJsonDeserializationFailure(ILogger logger, Exception ex, string? tag = Me);
}