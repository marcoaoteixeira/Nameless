using System.ComponentModel;
using System.Diagnostics;

namespace Nameless.WinApp.Infrastructure.Update;

/// <summary>
///     Default <see cref="IApplicationRelauncher"/> implementation.
/// </summary>
public sealed class ApplicationRelauncher : IApplicationRelauncher {
    /// <inheritdoc />
    public void RelaunchAndShutdown(string executablePath, string workingDirectoryPath) {
        try {
            var processStartInfo = new ProcessStartInfo(executablePath) {
                UseShellExecute = false,
                WorkingDirectory = workingDirectoryPath
            };

            using (Process.Start(processStartInfo)) { }
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) {
            throw new InvalidOperationException(
                $"Could not start '{executablePath}'.",
                ex
            );
        }

        System.Windows.Application.Current.Shutdown();
    }
}
