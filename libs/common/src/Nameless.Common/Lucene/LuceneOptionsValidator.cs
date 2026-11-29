using Microsoft.Extensions.Options;

namespace Nameless.Lucene;

/// <summary>
///     Lucene Options Validator
/// </summary>
public sealed class LuceneOptionsValidator : IValidateOptions<LuceneOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, LuceneOptions options) {
        if (string.IsNullOrWhiteSpace(options.DirectoryRelativePath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.DirectoryRelativePath)} cannot be null, empty or whitespace."
            );
        }

        if (SysPath.IsPathRooted(options.DirectoryRelativePath)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.DirectoryRelativePath)} cannot be absolute."
            );
        }

        return ValidateOptionsResult.Success;
    }
}