using Nameless.Contracts;

namespace Nameless.IO;

/// <summary>
///     Represents an absolute path to a file or directory. The path is
///     validated using the rules of the current OS and its directory
///     separators are normalized; it does not need to exist.
/// </summary>
public sealed class PathInfo {
    /// <summary>
    ///     Determines whether the specific file or directory exists.
    /// </summary>
    public bool Exists => SysPath.Exists(Value);

    /// <summary>
    ///     Gets the path value, using the current OS directory separator.
    /// </summary>
    public string Value { get; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PathInfo"/> class.
    /// </summary>
    /// <param name="path">
    ///     The absolute path to a file or directory.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     When <paramref name="path"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     When <paramref name="path"/> is empty, white space, relative
    ///     or contains invalid characters.
    /// </exception>
    public PathInfo(string path) {
        Throws.When.NullOrWhiteSpace(path);

        if (path.AsSpan().IndexOfAny(SysPath.GetInvalidPathChars()) >= 0) {
            throw new ArgumentException("The path contains invalid characters.", nameof(path));
        }

        if (!SysPath.IsPathFullyQualified(path)) {
            throw new ArgumentException("The path must be absolute.", nameof(path));
        }

        Value = PathHelper.Normalize(path);
    }

    /// <summary>
    ///     Converts a <see cref="string"/> to its <see cref="PathInfo"/> value.
    /// </summary>
    /// <param name="path">
    ///     The path.
    /// </param>
    /// <returns>
    ///     The <see cref="PathInfo"/> instance.
    /// </returns>
    public static implicit operator PathInfo(string path) {
        return new PathInfo(path);
    }

    /// <summary>
    ///     Converts a <see cref="PathInfo"/> to its <see cref="string"/> value.
    /// </summary>
    /// <param name="pathInfo">
    ///     The <see cref="PathInfo"/>.
    /// </param>
    /// <returns>
    ///     The path value.
    /// </returns>
    public static implicit operator string(PathInfo pathInfo) {
        return pathInfo.Value;
    }

    /// <inheritdoc />
    public override string ToString() {
        return Value;
    }
}
