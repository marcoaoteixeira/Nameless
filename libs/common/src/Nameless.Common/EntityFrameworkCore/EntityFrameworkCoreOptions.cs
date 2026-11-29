using Microsoft.EntityFrameworkCore;
using Nameless.Configuration;
using Nameless.Diagnostics.CodeAnalysis;

namespace Nameless.EntityFrameworkCore;

/// <summary>
///     Configuration options for the Entity Framework Core integration.
/// </summary>
[ExcludeFromCodeCoverage(Justification = CodeCoverage.Justifications.PocoStructure)]
[ConfigurationSectionKey("EntityFrameworkCore")]
public record EntityFrameworkCoreOptions {
    /// <summary>
    ///     Gets or sets the name of the connection string to use when
    ///     configuring the <see cref="DbContext"/>.
    ///     Defaults to <c>"default"</c>.
    /// </summary>
    public string ConnectionStringName { get; init; } = "default";
}