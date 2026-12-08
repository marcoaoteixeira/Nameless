using System.Reflection;
using Nameless;
using Nameless.IO;

namespace Nameless.WinApp.Infrastructure.Update;

/// <summary>
///     Default <see cref="ISystemUpdateEnvironment"/> implementation.
/// </summary>
public sealed class SystemUpdateEnvironment : ISystemUpdateEnvironment {
    /// <inheritdoc />
    public string InstallDirectoryPath => PathHelper.RemoveTrailingSlash(
        PathHelper.Normalize(AppContext.BaseDirectory)
    );

    /// <inheritdoc />
    public string ExecutablePath => Environment.ProcessPath ??
                                    throw new InvalidOperationException(
                                        "The current process path could not be determined."
                                    );

    /// <inheritdoc />
    public bool IsSelfUpdateEnabled => Assembly.GetEntryAssembly()?
                                               .GetCustomAttributes<AssemblyMetadataAttribute>()
                                               .Any(attribute => attribute is { Key: "Nameless.WinApp.SelfUpdate", Value: "Enabled" }) ?? false;
}
