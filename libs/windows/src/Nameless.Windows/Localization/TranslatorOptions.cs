using Nameless.Configuration;
using Nameless.Windows.Localization.Json;
using System.IO;

namespace Nameless.Windows.Localization;

/// <summary>
///     Configuration options for the translator subsystem. Bound from the
///     <c>Translator</c> configuration section.
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public record TranslatorOptions {
    /// <summary>
    ///     Gets the configuration section key for the options.
    /// </summary>
    public const string SectionKey = "Translator";

    /// <summary>
    ///     Root path, relative to the application's base directory, where the
    ///     per-culture JSON translation files (<c>{culture}.json</c>,
    ///     <c>neutral.json</c>) are located. Used by JSON-backed
    ///     <see cref="ITranslationFileProvider"/> implementations.
    /// </summary>
    public string RootPath { get; init; } = null!;

    /// <summary>
    ///     How long a <see cref="FileSystemWatcher"/>-backed
    ///     <see cref="ITranslationFileProvider"/> waits after the last file-system
    ///     event for a given file before reloading it and raising
    ///     <see cref="ITranslationFileProvider.Changed"/>. Coalesces the burst of
    ///     events a single save can raise (and successive quick edits) into a
    ///     single reload. Defaults to 300 milliseconds.
    /// </summary>
    public TimeSpan WatcherDebounceDelay { get; init; } = TimeSpan.FromMilliseconds(300);
}