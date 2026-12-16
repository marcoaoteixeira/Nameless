using Microsoft.Extensions.Configuration;

namespace Nameless.Configuration;

/// <summary>
///     Configuration Section Extension Methods
/// </summary>
public static class ConfigurationSectionExtensions {
    extension(IConfigurationSection self) {
        /// <summary>
        ///     Tries to get an instance of <typeparamref name="T"/> from the current
        ///     configuration section. If unable to bind, then throws
        ///     <see cref="ConfigurationSectionBindingException"/>.
        /// </summary>
        /// <typeparam name="T">
        ///     Type to bind.
        /// </typeparam>
        /// <returns>
        ///     An instance of <typeparamref name="T"/> that reflects the configuration
        ///     section.
        /// </returns>
        /// <exception cref="MissingConfigurationSectionException">
        ///     If section does not exist.
        /// </exception>
        /// <exception cref="ConfigurationSectionBindingException">
        ///     If not able to bind configuration section to <typeparamref name="T"/>
        /// </exception>
        public T GetOrThrow<T>() where T : class {
            if (!self.Exists()) {
                throw new MissingConfigurationSectionException(self.Path);
            }

            return self.Get<T>() ?? throw new ConfigurationSectionBindingException(
                sectionKey: self.Path,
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
    }
}
