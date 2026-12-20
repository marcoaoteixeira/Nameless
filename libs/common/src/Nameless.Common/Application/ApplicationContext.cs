using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nameless.Contracts;
using Nameless.IO;
using Nameless.IO.FileManager;
using Nameless.IO.FileManager.Physical;
using Nameless.ObjectModel;

namespace Nameless.Application;

/// <summary>
///     The application context.
/// </summary>
public class ApplicationContext : IApplicationContext {
    private readonly IOptions<ApplicationContextOptions> _options;
    private readonly ILogger<ApplicationContext> _logger;

    /// <inheritdoc />
    public string EnvironmentName => _options.Value.EnvironmentName;

    /// <inheritdoc />
    public string ApplicationName => _options.Value.ApplicationName;

    /// <inheritdoc />
    /// <remarks>
    ///     <para>
    ///         This <see cref="IFileManager"/> instance points to application's
    ///         data folder. The application's data folder is defined by option
    ///         <see cref="ApplicationContextOptions.ApplicationDataLocation"/>.
    ///     </para>
    ///     <para>
    ///         When <see cref="ApplicationDataLocation.Machine"/> then points to
    ///         <c>%ProgramData%</c> on Windows and <c>/user/share</c> on Linux/MacOS.
    ///     </para>
    ///     <para>
    ///         When <see cref="ApplicationDataLocation.User"/> then points to
    ///         <c>%LOCALAPPDATA%</c> on Windows and <c>~/.local/share</c> on Linux/MacOS.
    ///     </para>
    ///     <para>
    ///         When <see cref="ApplicationDataLocation.App"/> then points to
    ///         <c>App_Data</c> folder inside <see cref="AppContext.BaseDirectory"/>.
    ///     </para>
    /// </remarks>
    public IFileManager FileManager { get; }

    /// <inheritdoc />
    public string Version { get; }

    /// <summary>
    ///     Initializes a new instance of <see cref="ApplicationContext" />
    /// </summary>
    /// <param name="options">The application context options.</param>
    /// <param name="logger">The logger.</param>
    // NOTE: ApplicationContext should never inject anything beside options
    // or logger. We want to guarantee that we can use the object during
    // other objects resolution.
    public ApplicationContext(IOptions<ApplicationContextOptions> options, ILogger<ApplicationContext> logger) {
        _options = Throws.When.Null(options);
        _logger = Throws.When.Null(logger);

        FileManager = CreateApplicationDataFileExplorer();
        Version = GetVersion();
    }

    /// <inheritdoc />
    public string? GetEnvironmentVariable(string key) {
        return Environment.GetEnvironmentVariable(key);
    }

    private string GetApplicationDataDirectory() {
        var appName = PathHelper.Sanitize(ApplicationName);

        var applicationDataDirectory = _options.Value.ApplicationDataLocation switch {
            ApplicationDataLocation.Machine => SysPath.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.CommonApplicationData
            ), appName),

            ApplicationDataLocation.User => SysPath.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData
            ), appName),

            _ => SysPath.Combine(AppContext.BaseDirectory, "App_Data")
        };

        return PathHelper.Normalize(
            SysDirectory.CreateDirectory(applicationDataDirectory).FullName
        );
    }

    private PhysicalFileManager CreateApplicationDataFileExplorer() {
        var directoryPath = GetApplicationDataDirectory();

        try { return new PhysicalFileManager(directoryPath); }
        catch (Exception ex) {
            Log.SetApplicationDataDirectoryFailure(_logger, directoryPath, ex);

            throw;
        }
    }

    private string GetVersion() {
        var version = SemVersion.TryParse(_options.Value.Version, out var output)
            ? output
            : SemVersion.V1;

        return version.Format(includePrefix: true);
    }
}