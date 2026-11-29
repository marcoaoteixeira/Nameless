using FluentValidation;
using Nameless.Contracts;
using Nameless.Registration;

namespace Nameless.Hosting.Features.Validation;

/// <summary>
///     Validation registration options.
/// </summary>
public class FluentValidationHostFeatureOptions : AssemblyScanAware<FluentValidationHostFeatureOptions> {
    private readonly HashSet<Type> _validators = [];

    /// <summary>
    ///     Gets the registered validator types.
    /// </summary>
    public IReadOnlyCollection<Type> Validators => UseAssemblyScan
        ? ExecuteAssemblyScan(typeof(IValidator))
        : _validators;

    /// <summary>
    ///     Registers a validator by generic type parameter.
    /// </summary>
    /// <typeparam name="TFluentValidationValidator">The validator type.</typeparam>
    /// <returns>
    ///     The current <see cref="FluentValidationHostFeatureOptions"/> instance so other
    ///     actions can be chained.
    /// </returns>
    public FluentValidationHostFeatureOptions WithValidator<TFluentValidationValidator>()
        where TFluentValidationValidator : IValidator {
        return WithValidator(typeof(TFluentValidationValidator));
    }

    /// <summary>
    ///     Registers a validator by type.
    /// </summary>
    /// <param name="type">The validator type.</param>
    /// <returns>
    ///     The current <see cref="FluentValidationHostFeatureOptions"/> instance so other
    ///     actions can be chained.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    ///     if <paramref name="type"/> is not assignable from <see cref="IValidator"/>,
    ///     is an open generic type, or is a non-concrete type.
    /// </exception>
    public FluentValidationHostFeatureOptions WithValidator(Type type) {
        Throws.When.OpenGenericType(type);
        Throws.When.NonConcreteType(type);
        Throws.When.NonAssignableFrom(type, typeof(IValidator));

        _validators.Add(type);

        return this;
    }
}