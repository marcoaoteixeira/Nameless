using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Extensions.Options;

namespace Nameless.Web.Localization;

/// <summary>
///     Validates <see cref="JsonLocalizationOptions"/>.
/// </summary>
public sealed class JsonLocalizationOptionsValidator : IValidateOptions<JsonLocalizationOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, JsonLocalizationOptions options) {
        if (string.IsNullOrWhiteSpace(options.FileDirectoryRelativePath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.FileDirectoryRelativePath)} cannot be null, empty or whitespace."
            );
        }

        if (SysPath.IsPathRooted(options.FileDirectoryRelativePath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.FileDirectoryRelativePath)} cannot be absolute."
            );
        }

        if (options.FileDirectoryRelativePath.Split('/', '\\').Contains("..")) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.FileDirectoryRelativePath)} cannot contain '..' segments."
            );
        }

        if (!TryGetCulture(options.DefaultCulture, out _)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.DefaultCulture)} '{options.DefaultCulture}' is not a predefined, non-invariant culture."
            );
        }

        return ValidateOptionsResult.Success;
    }

    /// <summary>
    ///     Resolves a predefined, non-invariant culture by its name.
    /// </summary>
    internal static bool TryGetCulture(string? name, [NotNullWhen(true)] out CultureInfo? culture) {
        culture = null;

        if (string.IsNullOrWhiteSpace(name)) { return false; }

        try {
            var result = CultureInfo.GetCultureInfo(name, predefinedOnly: true);

            if (result.Name.Length == 0) { return false; }

            culture = result;

            return true;
        }
        catch (CultureNotFoundException) {
            return false;
        }
    }
}
