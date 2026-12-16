using System.Globalization;
using System.Text;
using Nameless.Contracts;

namespace Nameless.Web.Localization;

/// <summary>
///     Maps a type to the name of its section in the localization files.
/// </summary>
/// <remarks>
///     The section name is the C#-style full type name, for example
///     <c>MyApp.Pages.Map&lt;string, int&gt;</c> or <c>MyApp.Pages.Outer&lt;int&gt;.Inner</c>.
///     It is a persisted contract (see ADR-004): consumers write it in their
///     JSON files, so the rules must not change.
/// </remarks>
internal static class SectionNameFormatter {
    private static readonly Dictionary<Type, string> Aliases = new() {
        [typeof(bool)] = "bool",
        [typeof(byte)] = "byte",
        [typeof(sbyte)] = "sbyte",
        [typeof(char)] = "char",
        [typeof(decimal)] = "decimal",
        [typeof(double)] = "double",
        [typeof(float)] = "float",
        [typeof(int)] = "int",
        [typeof(uint)] = "uint",
        [typeof(nint)] = "nint",
        [typeof(nuint)] = "nuint",
        [typeof(long)] = "long",
        [typeof(ulong)] = "ulong",
        [typeof(short)] = "short",
        [typeof(ushort)] = "ushort",
        [typeof(object)] = "object",
        [typeof(string)] = "string"
    };

    /// <summary>
    ///     Formats <paramref name="type"/> as a section name.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The section name.</returns>
    /// <exception cref="ArgumentException">
    ///     When <paramref name="type"/> is a pointer or a by-ref type.
    /// </exception>
    internal static string Format(Type type) {
        Throws.When.Null(type);

        var builder = new StringBuilder();

        Append(builder, type);

        return builder.ToString();
    }

    private static void Append(StringBuilder builder, Type type) {
        if (type.IsPointer || type.IsByRef || type.IsFunctionPointer) {
            throw new ArgumentException($"Type '{type}' cannot be used as a localization section.", nameof(type));
        }

        if (Aliases.TryGetValue(type, out var alias)) {
            builder.Append(alias);

            return;
        }

        if (type.IsArray) {
            AppendArray(builder, type);

            return;
        }

        if (type.IsGenericParameter) {
            builder.Append(type.Name);

            return;
        }

        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying is not null) {
            Append(builder, underlying);
            builder.Append('?');

            return;
        }

        AppendNamed(builder, type);
    }

    private static void AppendArray(StringBuilder builder, Type type) {
        // C# writes jagged arrays outermost rank first (int[][,]), while the
        // element type nests the other way around, so collect ranks first.
        var ranks = new List<int>();
        var current = type;

        while (current.IsArray) {
            ranks.Add(current.GetArrayRank());
            current = current.GetElementType()!;
        }

        Append(builder, current);

        foreach (var rank in ranks) {
            builder.Append('[').Append(',', rank - 1).Append(']');
        }
    }

    private static void AppendNamed(StringBuilder builder, Type type) {
        if (!string.IsNullOrEmpty(type.Namespace)) {
            builder.Append(type.Namespace).Append('.');
        }

        // For a nested type, every type argument of the chain lives on the
        // innermost type; each level takes as many as its own arity.
        var arguments = type.IsGenericType ? type.GetGenericArguments() : [];
        var chain = new List<Type>();

        for (var current = type; current is not null; current = current.DeclaringType) {
            chain.Insert(0, current);
        }

        var used = 0;

        for (var index = 0; index < chain.Count; index++) {
            if (index > 0) { builder.Append('.'); }

            var name = chain[index].Name;
            var tick = name.IndexOf('`', StringComparison.Ordinal);

            if (tick < 0) {
                builder.Append(name);

                continue;
            }

            var arity = int.Parse(name.AsSpan(tick + 1), CultureInfo.InvariantCulture);

            builder.Append(name, 0, tick).Append('<');

            for (var position = 0; position < arity; position++) {
                if (position > 0) { builder.Append(", "); }

                Append(builder, arguments[used + position]);
            }

            builder.Append('>');

            used += arity;
        }
    }
}
