using Microsoft.Extensions.Configuration;
using Nameless.Configuration;

namespace Nameless.Web.Configuration;

/// <summary>
///     <see cref="IConfiguration"/> extension methods.
/// </summary>
internal static class ConfigurationExtensions {
    /// <param name="self">
    ///     The current <see cref="IConfiguration"/> instance.
    /// </param>
    extension(IConfiguration? self) {
        internal Dictionary<string, TPolicy> GetPolicies<TPolicy>() where TPolicy : class {
            if (self is null) { return []; }

            var attr = ConfigurationOptionsAttribute.GetFrom<TPolicy>();
            var section = self.GetSection(attr.SectionKey);

            if (!section.Exists()) { return []; }

            return attr.UseChildren
                ? section.GetChildren()
                         .ToDictionary(
                             keySelector: item => item.Key,
                             elementSelector: item => item.GetOrThrow<TPolicy>()
                         )
                : new Dictionary<string, TPolicy> { ["default"] = section.GetOrThrow<TPolicy>() };
        }
    }
}
