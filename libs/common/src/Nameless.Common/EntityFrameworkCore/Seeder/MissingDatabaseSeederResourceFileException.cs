namespace Nameless.EntityFrameworkCore.Seeder;

/// <summary>
///     Missing Database Seeder Resource Exception
/// </summary>
public class MissingDatabaseSeederResourceFileException : Exception {
    /// <summary>
    ///     Initializes a new instance of
    ///     <see cref="MissingDatabaseSeederResourceFileException"/> class.
    /// </summary>
    /// <param name="path">
    ///     The resource path.
    /// </param>
    public MissingDatabaseSeederResourceFileException(string path)
        : base($"Unable to locate database seeder resource file '{path}'.", innerException: null) { }
}