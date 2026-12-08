using Microsoft.EntityFrameworkCore;
using Nameless.Configuration;

namespace Nameless.EntityFrameworkCore;

/// <summary>
///     Configuration options for the Entity Framework Core integration.
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public record EntityFrameworkCoreOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "EntityFrameworkCore";

    /// <summary>
    ///     Gets or sets the name of the connection string to use when
    ///     configuring the <see cref="DbContext"/>.
    ///     Defaults to <c>"default"</c>.
    /// </summary>
    public string ConnectionStringName { get; init; } = "default";
}