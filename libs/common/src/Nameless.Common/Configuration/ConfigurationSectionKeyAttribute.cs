using System.Reflection;
using Nameless.Contracts;

namespace Nameless.Configuration;

/// <summary>
///     Enable a type to provide a key for its respective configuration
///     section.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ConfigurationSectionKeyAttribute : Attribute {
    /// <summary>
    ///     Gets the annotated type configuration section name.
    /// </summary>
    public string Key { get; }

    /// <summary>
    ///     Initializes a new instance of
    ///     <see cref="ConfigurationSectionKeyAttribute"/> class.
    /// </summary>
    /// <param name="key">
    ///     The key of the configuration section.
    /// </param>
    public ConfigurationSectionKeyAttribute(string key) {
        Key = Throws.When.NullOrWhiteSpace(key);
    }

    /// <summary>
    ///     Retrieves the configuration section key for a
    ///     type.
    /// </summary>
    /// <remarks>
    ///     If the type <typeparamref name="TType"/> is not annotated with the
    ///     <see cref="ConfigurationSectionKeyAttribute"/>, it returns the name of
    ///     the type.
    /// </remarks>
    /// <typeparam name="TType">
    ///     The type.
    /// </typeparam>
    /// <returns>
    ///     The configuration section key.
    /// </returns>
    public static string GetSectionKey<TType>() {
        return GetSectionKey(typeof(TType));
    }

    /// <summary>
    ///     Retrieves the configuration section key for a
    ///     type.
    /// </summary>
    /// <remarks>
    ///     If the <paramref name="type "/> is not annotated with the
    ///     <see cref="ConfigurationSectionKeyAttribute"/>, it returns the name of
    ///     the type.
    /// </remarks>
    /// <param name="type">
    ///     The type.
    /// </param>
    /// <returns>
    ///     The configuration section name.
    /// </returns>
    public static string GetSectionKey(Type type) {
        var attr = Throws.When.Null(type).GetCustomAttribute<ConfigurationSectionKeyAttribute>();

        return attr?.Key ?? type.Name;
    }
}
