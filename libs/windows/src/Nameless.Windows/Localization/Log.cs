using Microsoft.Extensions.Logging;

namespace Nameless.Windows.Localization;

internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Debug,
        message: "[{Tag}] Missing key '{MessageKey}'"
    )]
    internal static partial void MissingTranslationKey(ILogger logger, string messageKey, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] JSON deserialization failure for type '{Type}'. Key: {Key}"
    )]
    internal static partial void JsonDeserializationFailure(ILogger logger, Type type, string key, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Translation file deserialized to null — expected a JSON object grouping keys by section. Key: {Key}"
    )]
    internal static partial void JsonDeserializationNull(ILogger logger, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Section name is null, empty or white space — expected a non-empty section name. Key: {Key}"
    )]
    internal static partial void SectionNameNullOrWhiteSpace(ILogger logger, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Section '{SectionName}' deserialized to null — expected an object mapping keys to text. Key: {Key}"
    )]
    internal static partial void SectionEmpty(ILogger logger, string sectionName, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Entry key is null, empty or white space in section '{SectionName}' — expected a non-empty key. Key: {Key}"
    )]
    internal static partial void EntryKeyNullOrWhiteSpace(ILogger logger, string sectionName, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Entry value for key '{EntryKey}' in section '{SectionName}' is null, empty or white space — expected non-empty text. Key: {Key}"
    )]
    internal static partial void EntryValueForKeyNullOrWhiteSpace(ILogger logger, string entryKey, string sectionName, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Composed key '{ComposedKey}' collides across sections — check section '{SectionName}' and whichever other section also produces that key. Key: {Key}"
    )]
    internal static partial void ComposedKeyCollision(ILogger logger, string composedKey, string sectionName, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Translation file changed but could not be read; keeping the last known-good state. Key: {Key}"
    )]
    internal static partial void TranslationFileReloadFailure(ILogger logger, string key, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Warning,
        message: "[{Tag}] Unable to resolve culture '{Culture}'."
    )]
    internal static partial void UnableResolveCulture(ILogger logger, string culture, string? tag = Me);
}
