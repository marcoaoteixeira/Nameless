using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Nameless.Configuration;
using Nameless.Contracts;

namespace Nameless;

/// <summary>
///     <see cref="IServiceCollection"/> extension methods.
/// </summary>
public static class ServiceCollectionExtensions {
    /// <param name="self">
    ///     The current <see cref="IServiceCollection"/> instance.
    /// </param>
    extension(IServiceCollection self) {
        /// <summary>
        ///     Registers <typeparamref name="TOptions"/> in the service collection
        ///     and binds it to its configuration section.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The configuration section key is given by the
        ///         <see cref="ConfigurationSectionKeyAttribute"/> applied to
        ///         <typeparamref name="TOptions"/> or, when absent, by the type name.
        ///     </para>
        ///     <para>
        ///         When <see cref="ConfigurationSectionKeyAttribute.UseChildren"/>
        ///         is <see langword="false"/> (or the attribute is absent), the
        ///         section is bound to the default (unnamed) options instance.
        ///         When it is <see langword="true"/>, each child section is bound
        ///         to a named options instance whose name is the child key, which
        ///         can be resolved through <see cref="IOptionsMonitor{TOptions}.Get(string)"/>
        ///         or <see cref="IOptionsSnapshot{TOptions}.Get(string)"/>.
        ///     </para>
        ///     <para>
        ///         Calling this method multiple times does not bind the same
        ///         options instance more than once.
        ///     </para>
        /// </remarks>
        /// <typeparam name="TOptions">
        ///     The options type to register. It must be a reference type with a
        ///     public parameterless constructor so it can be instantiated by the
        ///     options infrastructure.
        /// </typeparam>
        /// <param name="configuration">
        ///     The configuration that contains the options section.
        /// </param>
        /// <returns>
        ///     The current <see cref="IServiceCollection"/> so other actions can
        ///     be chained.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     When <paramref name="configuration"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="MissingConfigurationException">
        ///     When the options configuration section does not exist.
        /// </exception>
        public IServiceCollection ConfigureOptionsFor<TOptions>(IConfiguration configuration) where TOptions : class {
            var sections = GetConfigurationSectionsFor<TOptions>(configuration);

            foreach (var (name, section) in sections) {
                self.ConfigureOptionsForCore<TOptions>(name, section);
            }

            return self;
        }

        /// <summary>
        ///     Registers <typeparamref name="TOptions"/> in the service collection,
        ///     binds it to its configuration section and validates it with
        ///     <typeparamref name="TValidateOptions"/> when the host starts.
        /// </summary>
        /// <remarks>
        ///     Follows the same binding rules as
        ///     <see cref="ConfigureOptionsFor{TOptions}(IServiceCollection, IConfiguration)"/>.
        ///     Every configured options instance (default or named) is validated
        ///     on start. Calling this method multiple times registers
        ///     <typeparamref name="TValidateOptions"/> only once.
        /// </remarks>
        /// <typeparam name="TOptions">
        ///     The options type to register. It must be a reference type with a
        ///     public parameterless constructor so it can be instantiated by the
        ///     options infrastructure.
        /// </typeparam>
        /// <typeparam name="TValidateOptions">
        ///     The <see cref="IValidateOptions{TOptions}"/> implementation used to
        ///     validate <typeparamref name="TOptions"/>. It is registered as a
        ///     singleton and resolved through dependency injection, so it may take
        ///     dependencies in its constructor as long as they are not scoped
        ///     services.
        /// </typeparam>
        /// <param name="configuration">
        ///     The configuration that contains the options section.
        /// </param>
        /// <returns>
        ///     The current <see cref="IServiceCollection"/> so other actions can
        ///     be chained.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     When <paramref name="configuration"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="MissingConfigurationException">
        ///     When the options configuration section does not exist.
        /// </exception>
        public IServiceCollection ConfigureOptionsFor<TOptions, TValidateOptions>(IConfiguration configuration)
            where TOptions : class
            where TValidateOptions : class, IValidateOptions<TOptions> {
            var sections = GetConfigurationSectionsFor<TOptions>(configuration);

            self.TryAddEnumerable(
                ServiceDescriptor.Singleton(
                    typeof(IValidateOptions<TOptions>), typeof(TValidateOptions)
                )
            );

            foreach (var (name, section) in sections) {
                self.ConfigureOptionsForCore<TOptions>(name, section)?.ValidateOnStart();
            }

            return self;
        }

        private OptionsBuilder<TOptions>? ConfigureOptionsForCore<TOptions>(string name, IConfigurationSection section) where TOptions : class {
            var builder = self.AddOptions<TOptions>(name);

            return self.IsBoundToConfiguration<TOptions>(builder.Name)
                ? null
                : builder.Bind(section);
        }

        private bool IsBoundToConfiguration<TOptions>(string name) where TOptions : class {
            return self.Any(
                descriptor => !descriptor.IsKeyedService &&
                              descriptor.ServiceType == typeof(IConfigureOptions<TOptions>) &&
                              descriptor.ImplementationInstance is NamedConfigureFromConfigurationOptions<TOptions> opts &&
                              opts.Name == name
            );
        }
    }

    private static (string Name, IConfigurationSection Section)[] GetConfigurationSectionsFor<TOptions>(IConfiguration configuration) {
        Throws.When.Null(configuration);

        var metadata = ConfigurationSectionKeyAttribute.GetMetadata<TOptions>();
        var root = configuration.GetSection(metadata.Key);

        if (!root.Exists()) {
            throw new MissingConfigurationException(root.Path);
        }

        return metadata.UseChildren
            ? [.. root.GetChildren().Select(child => (child.Key, child))]
            : [(Options.DefaultName, root)];
    }
}
