using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace Nameless.Web.Localization;

/// <summary>
///     Why? => https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/high-performance-logging
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class Log {
    [LoggerMessage(LogLevel.Information, message: "Localization file provider does not support change notifications. Auto reload is disabled for '{Directory}'.")]
    internal static partial void AutoReloadNotSupported(ILogger logger, string directory);

    [LoggerMessage(LogLevel.Error, message: "Localization file '{FileName}' could not be reloaded. Keeping its last known-good content.")]
    internal static partial void FileReloadFailed(ILogger logger, string fileName, Exception ex);

    [LoggerMessage(LogLevel.Error, message: "Localization file '{FileName}' maps to culture '{Culture}', which another file already provides. File ignored.")]
    internal static partial void DuplicateCultureFile(ILogger logger, string fileName, string culture);

    [LoggerMessage(LogLevel.Error, message: "Localization file for the default culture '{Culture}' is missing. Keeping its last known-good content.")]
    internal static partial void DefaultCultureFileMissing(ILogger logger, string culture);

    [LoggerMessage(LogLevel.Error, message: "Localization directory '{Directory}' could not be reloaded. Keeping the current content.")]
    internal static partial void ReloadFailed(ILogger logger, string directory, Exception ex);

    [LoggerMessage(LogLevel.Warning, message: "Localized string '{Name}' was not found in section '{Section}' for culture '{Culture}'.")]
    internal static partial void LocalizedStringNotFound(ILogger logger, string name, string section, string culture);
}
