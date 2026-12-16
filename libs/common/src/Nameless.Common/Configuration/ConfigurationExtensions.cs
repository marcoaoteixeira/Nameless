using Microsoft.Extensions.Configuration;

namespace Nameless.Configuration;

/// <summary>
///     <see cref="IConfiguration"/> extension methods.
/// </summary>
public static class ConfigurationExtensions {
    extension(IConfiguration self) {
        /// <summary>
        ///     Gets the configuration section associated with type
        ///     <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">
        ///     The type whose section key is resolved through
        ///     <see cref="ConfigurationOptionsAttribute"/>.
        /// </typeparam>
        /// <returns>
        ///     The <see cref="IConfigurationSection"/> whose matches the section key
        ///     from <see cref="ConfigurationOptionsAttribute"/> or the type name.
        ///     The returned section is never <see langword="null"/>, but it may not
        ///     exist; use <c>Exists()</c> to check.
        /// </returns>
        public IConfigurationSection GetSectionFor<T>() {
            return self.GetMetadata(typeof(T)).Section;
        }

        /// <summary>
        ///     Retrieves all children configuration sections from configuration section
        ///     provided by <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">
        ///     Type of the option.
        /// </typeparam>
        /// <returns>
        ///     A dictionary containing all options and section names.
        /// </returns>
        /// <exception cref="ConfigurationSectionBindingException">
        ///     If it was not able to convert the section into an instance of
        ///     <typeparamref name="T"/>
        /// </exception>
        public Dictionary<string, T> GetChildrenFor<T>() where T : class {
            var metadata = self.GetMetadata(typeof(T));

            if (!metadata.Attribute.UseChildren) {
                throw new InvalidOperationException(
                    "The current type does not enable configuration section children binding."
                );
            }

            return metadata.Section
                           .GetChildren()
                           .ToDictionary(
                               section => section.Key,
                               section => section.GetOrThrow<T>()
                           );
        }

        private (ConfigurationOptionsAttribute Attribute, IConfigurationSection Section) GetMetadata(Type type) {
            var attr = ConfigurationOptionsAttribute.GetFrom(type);
            var section = self.GetSection(attr.SectionKey);

            if (attr.IsRequired && !section.Exists()) {
                throw new MissingConfigurationSectionException(attr.SectionKey);
            }

            return (attr, section);
        }
    }
}
