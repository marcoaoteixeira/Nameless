namespace Nameless.Configuration;

/// <summary>
///     Exception thrown when required configuration is not present. Use this
///     exception to indicate a missing configuration section or a missing
///     key within a section.
/// </summary>
public sealed class MissingConfigurationSectionException : Exception {
    /// <summary>
    ///     Gets the configuration section key.
    /// </summary>
    public string SectionKey { get; }

    /// <summary>
    ///     Initializes a new instance of the
    ///     <see cref="MissingConfigurationSectionException"/> class.
    /// </summary>
    /// <param name="sectionKey">
    ///     The section key.
    /// </param>
    public MissingConfigurationSectionException(string sectionKey)
        : this(sectionKey, $"Missing configuration section '{sectionKey}'", inner: null) { }

    /// <summary>
    ///     Initializes a new instance of the
    ///     <see cref="MissingConfigurationSectionException"/> class.
    /// </summary>
    /// <param name="sectionKey">
    ///     The section key.
    /// </param>
    /// <param name="message">
    ///     The error message that explains the reason for the exception.
    /// </param>
    /// <param name="inner">
    ///     The exception that is the cause of the current exception,
    ///     or <see langword="null"/>.
    /// </param>
    public MissingConfigurationSectionException(string sectionKey, string message, Exception? inner)
        : base(message, inner) { SectionKey = sectionKey; }
}