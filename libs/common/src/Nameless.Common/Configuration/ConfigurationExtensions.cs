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
        ///     <see cref="ConfigurationSectionKeyAttribute"/>.
        /// </typeparam>
        /// <returns>
        ///     The <see cref="IConfigurationSection"/> whose matches the section key
        ///     from <see cref="ConfigurationSectionKeyAttribute"/> or the type name.
        ///     The returned section is never <see langword="null"/>, but it may not
        ///     exist; use <c>Exists()</c> to check.
        /// </returns>
        public IConfigurationSection GetSectionFor<T>() {
            return self.GetSection(
                ConfigurationSectionKeyAttribute.GetMetadata<T>().Key
            );
        }

        /// <summary>
        ///     Tries to get an instance of <typeparamref name="T"/> from the current
        ///     configuration section. If unable to bind, then throws
        ///     <see cref="ConfigurationBindingException"/>.
        /// </summary>
        /// <typeparam name="T">
        ///     Type to bind.
        /// </typeparam>
        /// <returns>
        ///     An instance of <typeparamref name="T"/> that reflects the configuration
        ///     section.
        /// </returns>
        /// <exception cref="MissingConfigurationException">
        ///     If section does not exist.
        /// </exception>
        /// <exception cref="ConfigurationBindingException">
        ///     If not able to bind configuration section to <typeparamref name="T"/>
        /// </exception>
        public T GetOrThrow<T>() where T : class {
            if (self is IConfigurationSection section && !section.Exists()) {
                throw new MissingConfigurationException(section.Path);
            }

            return self.Get<T>() ?? throw new ConfigurationBindingException(
                path: ((IConfigurationSection)self).Path,
                bindingType: typeof(T)
            );
        }

        /// <summary>
        ///     Gets an instance of <typeparamref name="T"/> from the current
        ///     configuration section. If unable to bind, then creates a new instance
        ///     and uses the <paramref name="configure"/> delegate, if provided.
        /// </summary>
        /// <typeparam name="T">
        ///     Type to bind.
        /// </typeparam>
        /// <returns>
        ///     An instance of <typeparamref name="T"/> that reflects the configuration
        ///     section.
        /// </returns>
        public T GetOrCreate<T>(Action<T>? configure = null) where T : class, new() {
            var instance = self.Get<T>() ?? new T();

            configure?.Invoke(instance);

            return instance;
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
        /// <exception cref="ConfigurationBindingException">
        ///     If it was not able to convert the section into an instance of
        ///     <typeparamref name="T"/>
        /// </exception>
        public Dictionary<string, T> GetAll<T>() where T : class {
            return self.GetSectionFor<T>()
                       .GetChildren()
                       .ToDictionary(
                           section => section.Key,
                           section => section.GetOrThrow<T>()
                       );
        }
    }
}
