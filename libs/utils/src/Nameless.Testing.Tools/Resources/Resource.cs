using Nameless.Contracts;

namespace Nameless.Testing.Tools.Resources;

/// <summary>
///     Resource (Base Class)
/// </summary>
public abstract class Resource {
    /// <summary>
    ///     Determines if the current resource exists.
    /// </summary>
    public abstract bool Exists { get; }

    /// <summary>
    ///     Gets the resource path.
    /// </summary>
    public string Path { get; }

    /// <summary>
    ///     Initializes a new instance of <see cref="Resource"/> class.
    /// </summary>
    /// <param name="path">
    ///     The path.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     if <paramref name="path"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     if <paramref name="path"/> is empty or whitespace only.
    /// </exception>
    protected Resource(string path) {
        Path = Throws.When.NullOrWhiteSpace(path);
    }

    /// <summary>
    ///     Opens the current resource as a readable <see cref="Stream"/>.
    /// </summary>
    /// <returns>
    ///     The <see cref="Stream"/>.
    /// </returns>
    public abstract Stream Open();

    /// <summary>
    ///     Reads all content from the resource as string.
    /// </summary>
    /// <returns>
    ///     The resource content as string.
    /// </returns>
    public virtual string GetContent() {
        if (!Exists) { return string.Empty; }

        using var stream = Open();
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}