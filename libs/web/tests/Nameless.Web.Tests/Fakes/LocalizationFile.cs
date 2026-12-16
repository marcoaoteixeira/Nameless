using System.Text.Json;

namespace Nameless.Web.Fakes;

/// <summary>
///     Builds localization file content.
/// </summary>
internal static class LocalizationFile {
    public static string Of(string section, params (string Key, string Text)[] texts) {
        return JsonSerializer.Serialize(new Dictionary<string, Dictionary<string, string>> {
            [section] = texts.ToDictionary(text => text.Key, text => text.Text)
        });
    }
}
