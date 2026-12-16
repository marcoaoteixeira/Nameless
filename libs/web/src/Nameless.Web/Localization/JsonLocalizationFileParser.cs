using System.Collections.Frozen;
using System.Text.Json;

namespace Nameless.Web.Localization;

/// <summary>
///     Parses a localization file shaped as
///     <c>{ "&lt;Section&gt;": { "&lt;Key&gt;": "&lt;Text&gt;" } }</c>.
/// </summary>
internal static class JsonLocalizationFileParser {
    private static readonly JsonDocumentOptions DocumentOptions = new() {
        AllowDuplicateProperties = false,
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow
    };

    /// <summary>
    ///     Parses the content of a localization file.
    /// </summary>
    /// <param name="stream">The file content.</param>
    /// <param name="fileName">The file name, used in error messages.</param>
    /// <returns>The texts, by section and key.</returns>
    /// <exception cref="InvalidDataException">
    ///     When the content is not valid JSON or does not have the expected shape.
    /// </exception>
    internal static FrozenDictionary<string, FrozenDictionary<string, string>> Parse(Stream stream, string fileName) {
        JsonDocument document;

        try {
            document = JsonDocument.Parse(stream, DocumentOptions);
        }
        catch (JsonException ex) {
            throw new InvalidDataException($"Localization file '{fileName}' is not valid JSON: {ex.Message}", ex);
        }

        using (document) {
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object) {
                throw new InvalidDataException($"Localization file '{fileName}' root must be an object.");
            }

            var sections = new Dictionary<string, FrozenDictionary<string, string>>(StringComparer.Ordinal);

            foreach (var section in root.EnumerateObject()) {
                if (section.Value.ValueKind != JsonValueKind.Object) {
                    throw new InvalidDataException(
                        $"Localization file '{fileName}', section '{section.Name}' must be an object."
                    );
                }

                var texts = new Dictionary<string, string>(StringComparer.Ordinal);

                foreach (var text in section.Value.EnumerateObject()) {
                    if (text.Value.ValueKind != JsonValueKind.String) {
                        throw new InvalidDataException(
                            $"Localization file '{fileName}', section '{section.Name}', key '{text.Name}' must be a string."
                        );
                    }

                    texts[text.Name] = text.Value.GetString()!;
                }

                sections[section.Name] = texts.ToFrozenDictionary(StringComparer.Ordinal);
            }

            return sections.ToFrozenDictionary(StringComparer.Ordinal);
        }
    }
}
