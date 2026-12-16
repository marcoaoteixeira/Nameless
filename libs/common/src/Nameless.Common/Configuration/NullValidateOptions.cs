using Microsoft.Extensions.Options;

namespace Nameless.Configuration;

/// <summary>
///     Null Validate Options
/// </summary>
/// <typeparam name="TOptions">
///     The options type.
/// </typeparam>
internal sealed class NullValidateOptions<TOptions> : IValidateOptions<TOptions> where TOptions : class {
    /// <inheritdoc />
    ValidateOptionsResult IValidateOptions<TOptions>.Validate(string? name, TOptions options) {
        return ValidateOptionsResult.Skip;
    }
}