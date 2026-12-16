using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Nameless.Contracts;

namespace Nameless.Configuration;

/// <summary>
///     Service Collection Extension Methods for Configuration
/// </summary>
public static class ServiceCollectionExtensions {
    /// <param name="self">
    ///     The current instance of <see cref="IServiceCollection"/> class.
    /// </param>
    extension(IServiceCollection self) {
        /// <summary>
        ///     Registers an option of <typeparamref name="TOptions"/> and binds it
        ///     to a configuration section given by attribute
        ///     <see cref="ConfigurationOptionsAttribute"/> or (when not present)
        ///     a configuration section given by the
        ///     <typeparamref name="TOptions"/>'s name.
        /// </summary>
        /// <typeparam name="TOptions">
        ///     Type of the options.
        /// </typeparam>
        /// <param name="configuration">
        ///     The configuration.
        /// </param>
        /// <param name="validateOnStart">
        ///     Whether it should validate on start.
        /// </param>
        /// <param name="validateDataAnnotations">
        ///     Whether data annotations on <typeparamref name="TOptions"/>
        ///     should be validated. When <see langword="false"/>, no
        ///     validation is registered.
        /// </param>
        /// <returns>
        ///     The current instance of <see cref="IServiceCollection"/> so other
        ///     actions can be chained.
        /// </returns>
        public IServiceCollection RegisterConfigurationOptions<TOptions>(IConfiguration configuration, bool validateOnStart = true, bool validateDataAnnotations = true) where TOptions : class {
            return self.RegisterConfigurationOptions<TOptions, NullValidateOptions<TOptions>>(configuration, validateOnStart, validateDataAnnotations);
        }

        /// <summary>
        ///     Registers an option of <typeparamref name="TOptions"/> and binds it
        ///     to a configuration section given by attribute
        ///     <see cref="ConfigurationOptionsAttribute"/> or (when not present)
        ///     a configuration section given by the
        ///     <typeparamref name="TOptions"/>'s name.
        /// </summary>
        /// <typeparam name="TOptions">
        ///     Type of the options.
        /// </typeparam>
        /// <typeparam name="TValidateOptions">
        ///     Type of the validate options implementation.
        /// </typeparam>
        /// <param name="configuration">
        ///     The configuration.
        /// </param>
        /// <param name="validateOnStart">
        ///     Whether it should validate on start.
        /// </param>
        /// <param name="validateDataAnnotations">
        ///     Whether data annotations on <typeparamref name="TOptions"/>
        ///     should be validated. When <see langword="false"/>, the only
        ///     validation registered is <typeparamref name="TValidateOptions"/>.
        /// </param>
        /// <returns>
        ///     The current instance of <see cref="IServiceCollection"/> so other
        ///     actions can be chained.
        /// </returns>
        /// <exception cref="MissingConfigurationSectionException">
        ///     When <see cref="ConfigurationOptionsAttribute.IsRequired"/> is
        ///     <see langword="true"/> and there is not configuration section
        ///     defined by <see cref="ConfigurationOptionsAttribute.SectionKey"/>.
        /// </exception>
        public IServiceCollection RegisterConfigurationOptions<TOptions, TValidateOptions>(IConfiguration configuration, bool validateOnStart = true, bool validateDataAnnotations = true)
            where TOptions : class
            where TValidateOptions : class, IValidateOptions<TOptions> {
            Throws.When.Null(configuration);

            var attr = ConfigurationOptionsAttribute.GetFrom<TOptions>();
            var root = configuration.GetSection(attr.SectionKey);

            if (attr.IsRequired && !root.Exists()) {
                throw new MissingConfigurationSectionException(attr.SectionKey);
            }

            if (typeof(TValidateOptions) != typeof(NullValidateOptions<TOptions>)) {
                self.TryAddEnumerable(
                    ServiceDescriptor.Singleton<IValidateOptions<TOptions>, TValidateOptions>()
                );
            }

            var sections = attr.UseChildren
                ? root.GetChildren().Select(section => (section.Key, Section: section))
                : [(Key: Options.DefaultName, Section: root)];

            foreach (var tuple in sections) {
                if (HasOptions(tuple.Key)) { continue; }

                var builder = tuple.Key == Options.DefaultName
                    ? self.AddOptions<TOptions>()
                    : self.AddOptions<TOptions>(tuple.Key);

                if (tuple.Section.Exists()) {
                    builder.Bind(tuple.Section);
                }

                if (validateDataAnnotations) {
                    builder.ValidateDataAnnotations();
                }

                if (validateOnStart) {
                    builder.ValidateOnStart();
                }
            }

            return self;

            bool HasOptions(string name) {
                return self.Any(descriptor => descriptor is { IsKeyedService: false } &&
                                              descriptor.ServiceType == typeof(IConfigureOptions<TOptions>) &&
                                              descriptor.ImplementationInstance is NamedConfigureFromConfigurationOptions<TOptions> impl &&
                                              string.Equals(impl.Name, name, StringComparison.Ordinal));
            }
        }
    }
}