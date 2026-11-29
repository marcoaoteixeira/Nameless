using Microsoft.Extensions.Options;

namespace Nameless.EntityFrameworkCore;

/// <summary>
///     Entity Framework Core Options Validator
/// </summary>
public class EntityFrameworkCoreOptionsValidator : IValidateOptions<EntityFrameworkCoreOptions> {
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, EntityFrameworkCoreOptions options) {
        if (string.IsNullOrWhiteSpace(options.ConnectionStringName)) {
            return ValidateOptionsResult.Fail(
                $"{nameof(options.ConnectionStringName)} cannot be null, empty or whitespace."
            );
        }

        return ValidateOptionsResult.Success;
    }
}