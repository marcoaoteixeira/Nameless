using System.Globalization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Nameless.Contracts;

namespace Nameless.Web.Localization;

/// <summary>
///     An <see cref="IStringLocalizer"/> that reads one section of the JSON
///     localization files.
/// </summary>
/// <remarks>
///     Lookups fall back per key: <see cref="CultureInfo.CurrentUICulture"/>,
///     its parents, the default culture and its parents.
/// </remarks>
internal sealed class JsonStringLocalizer : IStringLocalizer {
    private readonly JsonLocalizationStore _store;
    private readonly string _section;
    private readonly ILogger _logger;

    /// <summary>
    ///     Initializes a new instance of the <see cref="JsonStringLocalizer"/> class.
    /// </summary>
    /// <param name="store">The localization store.</param>
    /// <param name="section">The section name.</param>
    /// <param name="logger">The logger.</param>
    internal JsonStringLocalizer(JsonLocalizationStore store, string section, ILogger logger) {
        _store = store;
        _section = section;
        _logger = logger;
    }

    /// <inheritdoc />
    public LocalizedString this[string name] {
        get {
            Throws.When.Null(name);

            foreach (var culture in GetLookupChain()) {
                if (_store.GetSection(culture, _section)?.TryGetValue(name, out var value) == true) {
                    return new LocalizedString(name, value, resourceNotFound: false, searchedLocation: _section);
                }
            }

            Log.LocalizedStringNotFound(_logger, name, _section, CultureInfo.CurrentUICulture.Name);

            return new LocalizedString(name, name, resourceNotFound: true, searchedLocation: _section);
        }
    }

    /// <inheritdoc />
    public LocalizedString this[string name, params object[] arguments] {
        get {
            var localized = this[name];
            var value = string.Format(CultureInfo.CurrentCulture, localized.Value, arguments);

            return new LocalizedString(name, value, localized.ResourceNotFound, _section);
        }
    }

    /// <inheritdoc />
    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) {
        var cultures = includeParentCultures
            ? GetLookupChain()
            : [CultureInfo.CurrentUICulture.Name];
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<LocalizedString>();

        foreach (var culture in cultures) {
            var texts = _store.GetSection(culture, _section);

            if (texts is null) { continue; }

            foreach (var text in texts) {
                if (seen.Add(text.Key)) {
                    result.Add(new LocalizedString(text.Key, text.Value, resourceNotFound: false, searchedLocation: _section));
                }
            }
        }

        return result;
    }

    private List<string> GetLookupChain() {
        var chain = new List<string>();

        AddWithParents(chain, CultureInfo.CurrentUICulture);
        AddWithParents(chain, _store.DefaultCulture);

        return chain;
    }

    private static void AddWithParents(List<string> chain, CultureInfo culture) {
        for (var current = culture; current.Name.Length > 0; current = current.Parent) {
            if (!chain.Contains(current.Name)) {
                chain.Add(current.Name);
            }
        }
    }
}
