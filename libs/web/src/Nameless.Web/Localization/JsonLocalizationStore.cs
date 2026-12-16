using System.Collections.Frozen;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Nameless.Web.Hosting.Features.Localization;
using CultureTexts = System.Collections.Frozen.FrozenDictionary<string, System.Collections.Frozen.FrozenDictionary<string, string>>;

namespace Nameless.Web.Localization;

/// <summary>
///     Loads the localization files at construction and keeps them current
///     when they change.
/// </summary>
/// <remarks>
///     Readers access an immutable snapshot that is replaced as a whole, so
///     they never lock. Only the reload, which runs one at a time, writes it.
/// </remarks>
internal sealed class JsonLocalizationStore : IDisposable {
    /// <summary>
    ///     The delay between the last change notification and the reload.
    /// </summary>
    internal static readonly TimeSpan DefaultReloadDelay = TimeSpan.FromMilliseconds(250);

    private readonly IFileProvider _fileProvider;
    private readonly ILogger<JsonLocalizationStore> _logger;
    private readonly TimeSpan _reloadDelay;
    private readonly string _directory;
    private readonly Lock _reloadGate = new();

    private volatile FrozenDictionary<string, CultureTexts> _cultures;
    private volatile bool _disposed;
    private IDisposable? _watch;
    private ITimer? _timer;

    /// <summary>
    ///     Gets the default culture.
    /// </summary>
    internal CultureInfo DefaultCulture { get; }

    /// <summary>
    ///     Gets the cultures loaded at startup.
    /// </summary>
    internal IReadOnlyList<CultureInfo> StartupCultures { get; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="JsonLocalizationStore"/> class.
    /// </summary>
    public JsonLocalizationStore(
        [FromKeyedServices(JsonLocalizationWebHostFeature.FileProviderServiceKey)] IFileProvider fileProvider,
        IOptions<JsonLocalizationOptions> options,
        TimeProvider timeProvider,
        ILogger<JsonLocalizationStore> logger)
        : this(fileProvider, options, timeProvider, logger, DefaultReloadDelay) { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="JsonLocalizationStore"/> class.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     When the localization files cannot be loaded.
    /// </exception>
    internal JsonLocalizationStore(
        IFileProvider fileProvider,
        IOptions<JsonLocalizationOptions> options,
        TimeProvider timeProvider,
        ILogger<JsonLocalizationStore> logger,
        TimeSpan reloadDelay) {
        _fileProvider = fileProvider;
        _logger = logger;
        _reloadDelay = reloadDelay;

        var value = options.Value;

        _directory = value.FileDirectoryRelativePath.Trim('/', '\\');

        DefaultCulture = JsonLocalizationOptionsValidator.TryGetCulture(value.DefaultCulture, out var culture)
            ? culture
            : throw new InvalidOperationException($"Default culture '{value.DefaultCulture}' is not valid.");

        // Watch before loading, so a change made during the load is not missed.
        if (value.AutoReload) { StartWatching(timeProvider); }

        try {
            _cultures = Load();
        }
        catch {
            // The instance never reaches the container, so release the watch here.
            Dispose();

            throw;
        }

        StartupCultures = [.. _cultures.Keys.Select(CultureInfo.GetCultureInfo)];
    }

    /// <summary>
    ///     Gets the texts of a section for a culture.
    /// </summary>
    /// <param name="culture">The culture name.</param>
    /// <param name="section">The section name.</param>
    /// <returns>
    ///     The texts by key, or <see langword="null"/> when the culture or the
    ///     section does not exist.
    /// </returns>
    internal IReadOnlyDictionary<string, string>? GetSection(string culture, string section) {
        return _cultures.TryGetValue(culture, out var sections) &&
               sections.TryGetValue(section, out var texts)
            ? texts
            : null;
    }

    /// <summary>
    ///     Reloads every localization file. Invalid files keep their last
    ///     known-good content.
    /// </summary>
    internal void Reload() {
        lock (_reloadGate) {
            if (_disposed) { return; }

            try {
                var reloaded = ReloadCultures();

                if (_disposed) { return; }

                _cultures = reloaded;
            }
            catch (Exception ex) {
                Log.ReloadFailed(_logger, _directory, ex);
            }
        }
    }

    /// <inheritdoc />
    public void Dispose() {
        if (_disposed) { return; }

        _disposed = true;
        _watch?.Dispose();
        _timer?.Dispose();
    }

    private void StartWatching(TimeProvider timeProvider) {
        var filter = $"{_directory}/*.json";

        if (!_fileProvider.Watch(filter).ActiveChangeCallbacks) {
            Log.AutoReloadNotSupported(_logger, _directory);

            return;
        }

        var timer = timeProvider.CreateTimer(_ => Reload(), state: null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

        _timer = timer;
        _watch = ChangeToken.OnChange(
            () => _fileProvider.Watch(filter),
            () => timer.Change(_reloadDelay, Timeout.InfiniteTimeSpan)
        );
    }

    private FrozenDictionary<string, CultureTexts> Load() {
        var result = new Dictionary<string, CultureTexts>(StringComparer.Ordinal);

        foreach (var file in GetFiles()) {
            var culture = GetCulture(file);

            if (result.ContainsKey(culture.Name)) {
                throw new InvalidOperationException(
                    $"Localization file '{file.Name}' maps to culture '{culture.Name}', which another file already provides."
                );
            }

            try {
                result[culture.Name] = Read(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
                throw new InvalidOperationException($"Localization file '{file.Name}' could not be read.", ex);
            }
        }

        if (!result.ContainsKey(DefaultCulture.Name)) {
            throw new InvalidOperationException(
                $"Localization file for the default culture '{DefaultCulture.Name}' was not found in '{_directory}'."
            );
        }

        return result.ToFrozenDictionary(StringComparer.Ordinal);
    }

    private FrozenDictionary<string, CultureTexts> ReloadCultures() {
        var current = _cultures;
        var result = new Dictionary<string, CultureTexts>(StringComparer.Ordinal);

        foreach (var file in GetFiles()) {
            CultureInfo culture;

            try {
                culture = GetCulture(file);
            }
            catch (InvalidOperationException ex) {
                Log.FileReloadFailed(_logger, file.Name, ex);

                continue;
            }

            if (result.ContainsKey(culture.Name)) {
                Log.DuplicateCultureFile(_logger, file.Name, culture.Name);

                continue;
            }

            try {
                result[culture.Name] = Read(file);
            }
            catch (Exception ex) {
                Log.FileReloadFailed(_logger, file.Name, ex);

                if (current.TryGetValue(culture.Name, out var previous)) {
                    result[culture.Name] = previous;
                }
            }
        }

        if (!result.ContainsKey(DefaultCulture.Name)) {
            Log.DefaultCultureFileMissing(_logger, DefaultCulture.Name);

            result[DefaultCulture.Name] = current[DefaultCulture.Name];
        }

        return result.ToFrozenDictionary(StringComparer.Ordinal);
    }

    private IEnumerable<IFileInfo> GetFiles() {
        var contents = _fileProvider.GetDirectoryContents(_directory);

        if (!contents.Exists) {
            throw new InvalidOperationException($"Localization directory '{_directory}' was not found.");
        }

        return contents.Where(file => !file.IsDirectory &&
                                      file.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
    }

    private static CultureInfo GetCulture(IFileInfo file) {
        var name = SysPath.GetFileNameWithoutExtension(file.Name);

        return JsonLocalizationOptionsValidator.TryGetCulture(name, out var culture)
            ? culture
            : throw new InvalidOperationException(
                $"Localization file '{file.Name}' name is not a predefined, non-invariant culture."
            );
    }

    private static CultureTexts Read(IFileInfo file) {
        using var stream = file.CreateReadStream();

        return JsonLocalizationFileParser.Parse(stream, file.Name);
    }
}
