using System.Reflection;
using Nameless.IO;

namespace Nameless.Testing.Tools.Resources;

/// <summary>
///     Resource Helper:
/// </summary>
public static class ResourcesHelper {
    private const string ROOT_DIRECTORY_NAME = "Resources";

    /// <summary>
    ///     Retrieves a resource file from the current
    /// </summary>
    /// <param name="relativePath"></param>
    /// <param name="createCopy"></param>
    /// <returns></returns>
    public static PhysicalResource GetResource(string relativePath, bool createCopy = true) {
        var resourceFilePath = GetResourceFilePath(Assembly.GetCallingAssembly(), relativePath);

        return new PhysicalResource(
            path: createCopy ? CreateResourceCopy(resourceFilePath) : resourceFilePath,
            deleteOnDispose: createCopy
        );
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="extension"></param>
    /// <returns></returns>
    public static PhysicalResource CreateTemporary(string extension = ".dat") {
        var resourceFilePath = SysPath.Combine(
            SysPath.GetTempPath(),
            $"{Guid.CreateVersion7():N}{extension}"
        );

        return new PhysicalResource(resourceFilePath, deleteOnDispose: true);
    }

    private static string GetResourceFilePath(Assembly assembly, string relativeFilePath) {
        var root = SysPath.Combine(assembly.GetDirectoryPath(), ROOT_DIRECTORY_NAME);

        SysDirectory.CreateDirectory(root);

        var filePath = SysPath.IsPathRooted(relativeFilePath)
            ? SysPath.GetFullPath(relativeFilePath)
            : SysPath.GetFullPath(relativeFilePath, root);

        filePath = PathHelper.Normalize(filePath);

        if (!filePath.StartsWith(root)) {
            throw new UnauthorizedAccessException("The specified relativePath is outside the root directory.");
        }

        if (!SysFile.Exists(filePath)) {
            throw new FileNotFoundException("Couldn't locate the specified file.", relativeFilePath);
        }

        return filePath;
    }

    private static string CreateResourceCopy(string sourceFilePath) {
        var fileExtension = SysPath.GetExtension(sourceFilePath);
        var fileName = $"{Guid.CreateVersion7():N}{fileExtension}";

        var destinationFilePath = SysPath.Combine(SysPath.GetTempPath(), fileName);

        SysDirectory.CreateDirectory(SysPath.GetTempPath());
        SysFile.Copy(sourceFilePath, destinationFilePath, overwrite: true);

        return destinationFilePath;
    }
}

