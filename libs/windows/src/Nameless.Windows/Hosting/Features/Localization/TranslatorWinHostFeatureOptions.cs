using Nameless.Contracts;
using Nameless.Registration;
using Nameless.Windows.Localization;

namespace Nameless.Windows.Hosting.Features.Localization;

/// <summary>
///     Fluent registration options for the translator subsystem.
/// </summary>
public class TranslatorWinHostFeatureOptions : AssemblyScanAware<TranslatorWinHostFeatureOptions> {
    private static readonly Type TranslatorType = typeof(ITranslator);

    /// <summary>
    ///     The concrete <see cref="ITranslator"/> type to register.
    ///     <see langword="null"/> when assembly scanning resolves the type
    ///     instead.
    /// </summary>
    public Type? Translator {
        get => UseAssemblyScan
            // Types implementing ITranslator<> are excluded the same way
            // WithTranslator(Type) rejects them explicitly: registering one
            // as the root would build a DI cycle (root -> ITranslatorFactory
            // -> root, ADR-003).
            ? ExecuteAssemblyScan(TranslatorType).SingleOrDefault(type => !type.HasInterface(typeof(ITranslator<>)))
            : field;
        private set;
    }

    /// <summary>
    ///     Explicitly sets the translator implementation type.
    /// </summary>
    /// <typeparam name="TTranslator">
    ///     Type of the translator.
    /// </typeparam>
    /// <returns>
    ///     This instance for fluent chaining.
    /// </returns>
    public TranslatorWinHostFeatureOptions WithTranslator<TTranslator>() where TTranslator : ITranslator {
        return WithTranslator(typeof(TTranslator));
    }

    /// <summary>
    ///     Explicitly sets the <see cref="ITranslator"/> implementation type.
    ///     Overrides assembly scanning when called.
    /// </summary>
    /// <param name="type">
    ///     A concrete type that implements <see cref="ITranslator"/>.
    /// </param>
    /// <returns>
    ///     This instance for fluent chaining.
    /// </returns>
    public TranslatorWinHostFeatureOptions WithTranslator(Type type) {
        Throws.When.NonConcreteType(type);
        Throws.When.OpenGenericType(type);
        Throws.When.NonAssignableFrom(type, lhs: TranslatorType);

        // Registering a Translator<X> as the root would build a DI cycle:
        // root -> ITranslatorFactory -> root (ADR-003).
        if (type.HasInterface(typeof(ITranslator<>))) {
            throw new ArgumentException(
                message: $@"'{type.GetPrettyName()}' implements ITranslator<T> and cannot be the root ITranslator.",
                paramName: nameof(type)
            );
        }

        Translator = type;

        return this;
    }
}