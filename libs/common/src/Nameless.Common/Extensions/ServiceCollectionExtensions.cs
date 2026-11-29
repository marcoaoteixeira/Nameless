using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Nameless.Configuration;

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
        ///     Configures the specified options type by binding it to a
        ///     configuration section with a name derived from the type,
        ///     using the provided configuration source.
        /// </summary>
        /// <remarks>
        ///     The section name is determined using the
        ///     <see cref="ConfigurationSectionKeyAttribute"/> applied to the
        ///     options type, or the type name if the attribute is not
        ///     present. This method simplifies options binding by
        ///     automatically selecting the appropriate configuration section.
        /// </remarks>
        /// <typeparam name="TOptions">
        ///     The options class to configure. Must be a reference type.
        /// </typeparam>
        /// <param name="configuration">
        ///     The configuration source to use for binding. If
        ///     <see langword="null"/>, the options type is registered with
        ///     default values. If a configuration section is provided, it is
        ///     used directly; otherwise, the section matching the options type
        ///     name is retrieved from the configuration root.
        /// </param>
        /// <returns>
        ///     The current instance of <see cref="IServiceCollection"/> so
        ///     other actions can be chained.
        /// </returns>
        public IServiceCollection ConfigureOptions<TOptions>(IConfiguration? configuration = null) where TOptions : class {
            // solve it fast, if null them apply the empty delegate
            if (configuration is null) {
                return self.AddOptions<TOptions>().Services;
            }

            var section = configuration.GetSectionFor<TOptions>();

            return self.Configure<TOptions>(section);
        }

        /// <summary>
        ///     Registers <typeparamref name="TOptions"/> in the service collection,
        ///     validated by <typeparamref name="TValidateOptions"/> when the host
        ///     starts.
        /// </summary>
        /// <typeparam name="TOptions">
        ///     The options type to register. It must be a reference type with a public
        ///     parameterless constructor so it can be instantiated by the options
        ///     infrastructure.
        /// </typeparam>
        /// <typeparam name="TValidateOptions">
        ///     The <see cref="IValidateOptions{TOptions}"/> implementation used to
        ///     validate <typeparamref name="TOptions"/>. It is registered as a
        ///     singleton and resolved through dependency injection, so it may take
        ///     dependencies in its constructor as long as they are not scoped services.
        /// </typeparam>
        /// <param name="configuration">
        ///     The configuration used to bind <typeparamref name="TOptions"/>. When
        ///     provided, the section returned by <![CDATA[GetSectionFor<TOptions>()]]>
        ///     is bound to the options instance and changes to it are tracked if the
        ///     underlying provider supports reloading. When <see langword="null"/>, no
        ///     binding is performed and the options retain their default values or
        ///     those set by other configuration actions.
        /// </param>
        /// <param name="name">
        ///     The name of the options instance. When <see langword="null"/>,
        ///     <see cref="Options.DefaultName"/> is used.
        /// </param>
        /// <returns>
        ///     The <see cref="OptionsBuilder{TOptions}"/> for
        ///     <typeparamref name="TOptions"/>, so that further configuration calls can
        ///     be chained. Use <see cref="OptionsBuilder{TOptions}.Services"/> to get
        ///     back to the <see cref="IServiceCollection"/>.
        /// </returns>
        public OptionsBuilder<TOptions> RegisterOptionsWithValidation<TOptions, TValidateOptions>(IConfiguration? configuration = null, string? name = null)
            where TOptions : class
            where TValidateOptions : class, IValidateOptions<TOptions> {

            self.TryAddEnumerable(
                ServiceDescriptor.Singleton(typeof(IValidateOptions<TOptions>), typeof(TValidateOptions))
            );

            var builder = self.AddOptions<TOptions>(name ?? Options.DefaultName);

            if (configuration is not null) {
                builder.Bind(configuration.GetSectionFor<TOptions>());
            }

            return builder.ValidateOnStart();
        }
    }
}
