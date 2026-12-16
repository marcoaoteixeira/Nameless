using System.Reflection;
using Nameless.Contracts;

namespace Nameless.Configuration;

/// <summary>
///     Enable a type to provide a key for its respective configuration
///     section.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ConfigurationOptionsAttribute : Attribute {
    /// <summary>
    ///     Gets the annotated type configuration section key.
    /// </summary>
    public string SectionKey { get; }

    /// <summary>
    ///     When enabled, the system uses the configuration section's child
    ///     elements as the source of options instead of the root element.
    /// </summary>
    public bool UseChildren { get; set; }

    /// <summary>
    ///     Whether the configuration section for the options must exist.
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    ///     Initializes a new instance of
    ///     <see cref="ConfigurationOptionsAttribute"/> class.
    /// </summary>
    /// <param name="key">
    ///     The key of the configuration section.
    /// </param>
    public ConfigurationOptionsAttribute(string key) {
        SectionKey = Throws.When.NullOrWhiteSpace(key);
    }

    /// <summary>
    ///     Retrieves the attribute from the type argument if it exists; otherwise
    ///     creates an instance of <see cref="ConfigurationOptionsAttribute"/>
    ///     setting the <see cref="SectionKey"/> with the type's name.
    /// </summary>
    /// <typeparam name="TOptions">
    ///     The options type.
    /// </typeparam>
    /// <returns>
    ///     An instance of <see cref="ConfigurationOptionsAttribute"/> class.
    /// </returns>
    public static ConfigurationOptionsAttribute GetFrom<TOptions>() {
        return GetFrom(typeof(TOptions));
    }

    /// <summary>
    ///     Retrieves the attribute from the type argument if it exists; otherwise
    ///     creates an instance of <see cref="ConfigurationOptionsAttribute"/>
    ///     setting the <see cref="SectionKey"/> with the type's name.
    /// </summary>
    /// <param name="type">
    ///     The options type.
    /// </param>
    /// <returns>
    ///     An instance of <see cref="ConfigurationOptionsAttribute"/> class.
    /// </returns>
    public static ConfigurationOptionsAttribute GetFrom(Type type) {
        return Throws.When.Null(type).GetCustomAttribute<ConfigurationOptionsAttribute>() ??
               new ConfigurationOptionsAttribute(type.Name);
    }
}