using System.Collections.Concurrent;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Nameless.Contracts;

namespace Nameless.Web.Localization;

/// <summary>
///     Creates <see cref="JsonStringLocalizer"/> instances, one per section.
/// </summary>
internal sealed class JsonStringLocalizerFactory : IStringLocalizerFactory {
    private readonly ConcurrentDictionary<string, JsonStringLocalizer> _cache = new(StringComparer.Ordinal);
    private readonly JsonLocalizationStore _store;
    private readonly ILogger<JsonStringLocalizer> _logger;

    /// <summary>
    ///     Initializes a new instance of the <see cref="JsonStringLocalizerFactory"/> class.
    /// </summary>
    /// <param name="store">The localization store.</param>
    /// <param name="logger">The logger used by the localizers.</param>
    public JsonStringLocalizerFactory(JsonLocalizationStore store, ILogger<JsonStringLocalizer> logger) {
        _store = store;
        _logger = logger;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The section is the C#-style full name of <paramref name="resourceSource"/>.
    /// </remarks>
    public IStringLocalizer Create(Type resourceSource) {
        return Get(SectionNameFormatter.Format(Throws.When.Null(resourceSource)));
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The section is <paramref name="baseName"/>; <paramref name="location"/> is ignored.
    /// </remarks>
    public IStringLocalizer Create(string baseName, string location) {
        return Get(Throws.When.Null(baseName));
    }

    private JsonStringLocalizer Get(string section) {
        return _cache.GetOrAdd(section, key => new JsonStringLocalizer(_store, key, _logger));
    }
}
