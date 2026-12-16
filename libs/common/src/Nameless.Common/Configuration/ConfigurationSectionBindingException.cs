using Nameless.Contracts;

namespace Nameless.Configuration;

/// <summary>
///     Configuration binding exception.
/// </summary>
public class ConfigurationSectionBindingException : Exception {
    /// <summary>
    ///     Gets the configuration section key.
    /// </summary>
    public string SectionKey { get; }

    /// <summary>
    ///     Gets the binding type.
    /// </summary>
    public Type BindingType { get; }

    /// <summary>
    ///     Initializes a new instance of
    ///     <see cref="ConfigurationSectionBindingException"/> class.
    /// </summary>
    /// <param name="sectionKey">
    ///     The section key.
    /// </param>
    /// <param name="bindingType">
    ///     The binding type.
    /// </param>
    public ConfigurationSectionBindingException(string sectionKey, Type bindingType) : base($"Unable to bind configuration section '{sectionKey}' to type '{bindingType}'.", innerException: null) {
        SectionKey = Throws.When.NullOrWhiteSpace(sectionKey);
        BindingType = Throws.When.Null(bindingType);
    }
}
