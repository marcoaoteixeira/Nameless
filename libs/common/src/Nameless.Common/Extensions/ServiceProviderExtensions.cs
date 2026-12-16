using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Nameless;

/// <summary>
///     <see cref="IServiceProvider" /> extension methods.
/// </summary>
public static class ServiceProviderExtensions {
    /// <param name="self">
    ///     The current <see cref="IServiceProvider" /> instance.
    /// </param>
    extension(IServiceProvider self) {
        /// <summary>
        ///     Retrieves an instance of <see cref="ILogger{TCategoryName}" />
        ///     from the current <see cref="IServiceProvider" />.
        /// </summary>
        /// <typeparam name="TCategoryName">Type of the logger category.</typeparam>
        /// <returns>
        ///     An instance of <see cref="ILogger{TCategoryName}" />, if <see cref="ILoggerFactory" />
        ///     is available, otherwise; <see cref="NullLogger{T}" />.
        /// </returns>
        public ILogger<TCategoryName> GetLogger<TCategoryName>() {
            var logger = self.GetLoggerCore(typeof(TCategoryName)) as ILogger<TCategoryName>;

            return logger ?? NullLogger<TCategoryName>.Instance;
        }

        /// <summary>
        ///     Retrieves an instance of <see cref="ILogger" />
        ///     from the current <see cref="IServiceProvider" />.
        /// </summary>
        /// <param name="categoryType">Type of the logger category.</param>
        /// <returns>
        ///     An instance of <see cref="ILogger" />, if <see cref="ILoggerFactory" />
        ///     is available, otherwise; <see cref="NullLogger" />.
        /// </returns>
        public ILogger GetLogger(Type categoryType) {
            var logger = self.GetLoggerCore(categoryType);

            return logger ?? NullLogger.Instance;
        }

        private ILogger? GetLoggerCore(Type type) {
            return self
                   .GetService<ILoggerFactory>()?
                   .CreateLogger(type.FullName ?? type.Name);
        }
    }
}