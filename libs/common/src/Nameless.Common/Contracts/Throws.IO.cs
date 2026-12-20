using Nameless.IO;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nameless.Contracts;

public sealed partial class Throws {
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    /// <summary>
    ///     Ensure that the <paramref name="paramValue"/> path does not
    ///     navigate above its root (e.g. <c>../file.txt</c>).
    /// </summary>
    /// <param name="paramValue">
    ///     The path.
    /// </param>
    /// <param name="paramName">
    ///     The parameter name (optional).
    /// </param>
    /// <param name="message">
    ///     The exception message (optional).
    /// </param>
    /// <param name="exceptionCreator">
    ///     The exception creator (optional).
    /// </param>
    /// <returns>
    ///     The current <paramref name="paramValue"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     If <paramref name="paramValue"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     If <paramref name="paramValue"/> navigates above its root.
    /// </exception>
    [DebuggerStepThrough]
    public string PathNavigatesAboveRoot(string paramValue, [CallerArgumentExpression(nameof(paramValue))] string? paramName = null, string? message = null, Func<Exception>? exceptionCreator = null) {
        if (!PathHelper.NavigatesAboveRoot(paramValue)) {
            return paramValue;
        }

        throw exceptionCreator?.Invoke() ?? new ArgumentException(
            string.IsNullOrWhiteSpace(message)
                ? "The path escapes root."
                : message,
            paramName
        );
    }

    /// <summary>
    ///     Ensure that the <paramref name="paramValue"/> path is equal to
    ///     or starts with <paramref name="root"/>. Comparison is
    ///     case-insensitive on Windows and case-sensitive elsewhere.
    /// </summary>
    /// <param name="paramValue">
    ///     The path.
    /// </param>
    /// <param name="root">
    ///     The root path.
    /// </param>
    /// <param name="paramName">
    ///     The parameter name (optional).
    /// </param>
    /// <param name="message">
    ///     The exception message (optional).
    /// </param>
    /// <param name="exceptionCreator">
    ///     The exception creator (optional).
    /// </param>
    /// <returns>
    ///     The current <paramref name="paramValue"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     If <paramref name="paramValue"/> is not underneath
    ///     <paramref name="root"/>.
    /// </exception>
    [DebuggerStepThrough]
    public string PathUnderneathRoot(string paramValue, string root, [CallerArgumentExpression(nameof(paramValue))] string? paramName = null, string? message = null, Func<Exception>? exceptionCreator = null) {
        var rootWithSeparator = SysPath.EndsInDirectorySeparator(root) ? root : $"{root}{SysPath.DirectorySeparatorChar}";
        var isUnderneath = string.Equals(paramValue, root, PathComparison) ||
                           paramValue.StartsWith(rootWithSeparator, PathComparison);

        if (isUnderneath) {
            return paramValue;
        }

        throw exceptionCreator?.Invoke() ?? new ArgumentException(
            string.IsNullOrWhiteSpace(message)
                ? "The path escapes root."
                : message,
            paramName
        );
    }

    /// <summary>
    ///     Ensure that the <paramref name="paramValue"/> path does not
    ///     contain invalid path characters
    ///     (see <see cref="SysPath.GetInvalidPathChars"/>).
    /// </summary>
    /// <param name="paramValue">
    ///     The path.
    /// </param>
    /// <param name="paramName">
    ///     The parameter name (optional).
    /// </param>
    /// <param name="message">
    ///     The exception message (optional).
    /// </param>
    /// <param name="exceptionCreator">
    ///     The exception creator (optional).
    /// </param>
    /// <returns>
    ///     The current <paramref name="paramValue"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     If <paramref name="paramValue"/> contains invalid path
    ///     characters.
    /// </exception>
    [DebuggerStepThrough]
    public string PathHasInvalidChars(string paramValue, [CallerArgumentExpression(nameof(paramValue))] string? paramName = null, string? message = null, Func<Exception>? exceptionCreator = null) {
        if (paramValue.AsSpan().IndexOfAny(SysPath.GetInvalidPathChars()) < 0) {
            return paramValue;
        }

        throw exceptionCreator?.Invoke() ?? new ArgumentException(
            string.IsNullOrWhiteSpace(message)
                ? $"The path has one or more invalid chars: {string.Join(' ', SysPath.GetInvalidPathChars())}"
                : message,
            paramName
        );
    }

    /// <summary>
    ///     Ensure that the <paramref name="paramValue"/> path is not
    ///     rooted (see <see cref="SysPath.IsPathRooted(string?)"/>).
    /// </summary>
    /// <param name="paramValue">
    ///     The path.
    /// </param>
    /// <param name="paramName">
    ///     The parameter name (optional).
    /// </param>
    /// <param name="message">
    ///     The exception message (optional).
    /// </param>
    /// <param name="exceptionCreator">
    ///     The exception creator (optional).
    /// </param>
    /// <returns>
    ///     The current <paramref name="paramValue"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     If <paramref name="paramValue"/> is rooted.
    /// </exception>
    [DebuggerStepThrough]
    public string PathIsRooted(string paramValue, [CallerArgumentExpression(nameof(paramValue))] string? paramName = null, string? message = null, Func<Exception>? exceptionCreator = null) {
        if (!SysPath.IsPathRooted(paramValue)) {
            return paramValue;
        }

        throw exceptionCreator?.Invoke() ?? new ArgumentException(
            string.IsNullOrWhiteSpace(message)
                ? "The path cannot be absolute"
                : message,
            paramName
        );
    }

    /// <summary>
    ///     Ensure that the <paramref name="paramValue"/> path is
    ///     rooted (see <see cref="SysPath.IsPathRooted(string?)"/>).
    /// </summary>
    /// <param name="paramValue">
    ///     The path.
    /// </param>
    /// <param name="paramName">
    ///     The parameter name (optional).
    /// </param>
    /// <param name="message">
    ///     The exception message (optional).
    /// </param>
    /// <param name="exceptionCreator">
    ///     The exception creator (optional).
    /// </param>
    /// <returns>
    ///     The current <paramref name="paramValue"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     If <paramref name="paramValue"/> is not rooted.
    /// </exception>
    [DebuggerStepThrough]
    public string PathIsNotRooted(string paramValue, [CallerArgumentExpression(nameof(paramValue))] string? paramName = null, string? message = null, Func<Exception>? exceptionCreator = null) {
        if (SysPath.IsPathRooted(paramValue)) {
            return paramValue;
        }

        throw exceptionCreator?.Invoke() ?? new ArgumentException(
            string.IsNullOrWhiteSpace(message)
                ? "The path must be absolute"
                : message,
            paramName
        );
    }
}
