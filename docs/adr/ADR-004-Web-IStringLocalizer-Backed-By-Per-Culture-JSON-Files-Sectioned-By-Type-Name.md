# Nameless.Web localizes through `IStringLocalizer` backed by per-culture JSON files sectioned by C#-style full type name

* **Status:** Accepted
* **Group:** Architecture
* **Deciders:** Marco Teixeira (brainstorm, 2026-12-16; reviewed by software-architect and qa-engineer)
* **Date:** 2026-12-16
* **Scope:** `Nameless.Web` only.

## Context and Problem Statement

`Nameless.Web` hosts Blazor Server/SSR applications that need localized text. The standard ASP.NET Core
path is `AddLocalization()`, which backs `IStringLocalizer` with `.resx` files through
`ResourceManagerStringLocalizerFactory`. `.resx` files are hard to edit by hand, need a rebuild to change,
and cannot be reloaded while the application runs.

We want translations a person can edit in any text editor, one file per culture, reloaded on change
(`IChangeToken`), while consumers keep using the standard `IStringLocalizer<T>` contract that Blazor
components inject.

The file format and the rule that maps a type to its section in the file are a **persisted contract**:
every consuming application writes its JSON files against them, so changing either later breaks every
consumer. That is the reason for this ADR.

**Assumptions:**

* Blazor Server/SSR only. Files live on the server; WebAssembly is out of scope.
* Translation files are trusted, operator-supplied content.

## Decision Drivers

1. Consumers use the standard `Microsoft.Extensions.Localization.Abstractions` contract
   (`IStringLocalizer<T>`), so Blazor, and any library built on `IStringLocalizerFactory`, works unchanged.
2. Translations are hand-editable and reload without a restart.
3. A translation is easy to locate and add: the section for a type is predictable from its name.
4. Fail fast on bad input at startup; never take the application down because of a bad edit at runtime.
5. No new package and the smallest design that meets the drivers.

## Considered Options

### Storage

* **Per-culture JSON files, `{ "<Section>": { "<Key>": "<Text>" } }`** (chosen). The file name is the
  culture (`pt-BR.json`, `pt.json`). Parsed with `System.Text.Json`, which the shared framework already
  provides. Each file maps to one culture, so reload and error isolation work per file.
* **`.resx` with `ResourceManagerStringLocalizerFactory`**: rejected. It is built in, but it cannot be
  edited without tooling or reloaded at runtime (Driver 2).
* **A single file nested by culture**: rejected. Every edit reloads every culture, a bad edit affects all of
  them, and concurrent edits by translators conflict on one file.
* **A third-party JSON localizer package**: rejected. It adds a vendor dependency (Driver 5), and its file
  format and naming rules would become our contract without our control.

### Key shape

* **Section object, then key** (chosen). Sections group the keys of one type.
* **Flat `"Section.Key"` keys**: rejected. Section names are dotted type names, so the boundary between
  section and key would be ambiguous.

### Section name

* **C#-style full type name** (chosen): namespace + type, nested types joined with `.`, closed generic
  arguments in C# syntax with keyword aliases (`MyApp.Pages.Map<string, int>`). It is what a developer
  sees in code, so it is predictable (Driver 3).
* **`Type.FullName` as is**: rejected. It contains `+`, `` `1 `` and assembly-qualified generic arguments,
  which nobody can type correctly by hand.
* **Simple type name (`Type.Name`)**: rejected. Same-named types in different namespaces would share one
  section silently.

## Decision Outcome

1. **Contract.** `Nameless.Web` implements `IStringLocalizerFactory` and `IStringLocalizer` and registers
   `IStringLocalizer<>` → `StringLocalizer<>`. `AddLocalization()` is not called. No new package: the
   abstractions ship in the `Microsoft.AspNetCore.App` shared framework.
2. **Files.** One JSON file per culture in one directory (not recursive); the file name is the culture
   name; no neutral file. The root is an object of sections, each section an object of string texts.
   Duplicate properties, comments and trailing commas are rejected. Sections and keys are compared
   ordinally and case-sensitively; culture names are case-insensitive. A `.json` file whose name is not a
   culture is an error.
3. **Section naming (frozen contract).** `Create(Type)` maps a type to its section as follows:
   * namespace + `.` (none for the global namespace);
   * nested types joined with `.`, outermost first;
   * generic arity suffix removed, closed type arguments rendered recursively in C# syntax, joined with
     `", "`, using C# keyword aliases;
   * `Nullable<T>` → `T?`; arrays → `T[]`, `T[,]`; tuples rendered as `System.ValueTuple<…>`;
   * open generic definitions → parameter names (`Foo<T>`); pointer and by-ref types are rejected.

   `Create(baseName, location)` uses `baseName` as the section.
4. **Fallback, per key.** The current UI culture, then its parents, then the configured `DefaultCulture`,
   then its parents. A key found nowhere returns the key itself with `ResourceNotFound = true` and logs a
   warning.
5. **Failure policy.** Any invalid input at startup (options, file name, JSON, shape, duplicates, missing
   `DefaultCulture` file) stops the application. On reload, an invalid file logs an error and keeps its last
   known-good content; nothing escapes the reload callback.
6. **File source.** Files are read from an `IFileProvider` resolved as a keyed service; the default is the
   content-root provider, and an application replaces it with `AddKeyedSingleton`.

The implementation details (debounce, request localization, feature placement) are in
[the plan](../plans/web-json-localization.md).

### Consequences

* **Good:** Blazor components inject `IStringLocalizer<T>` as documented by Microsoft; nothing
  Nameless-specific leaks into consumer code.
* **Good:** translators edit plain JSON, and changes appear on the next render without a restart.
* **Good:** a broken edit at runtime never stops the application or blanks a culture.
* **Bad (accepted):** no compile-time key checking. A missing key renders as the key text and logs a warning.
* **Bad (accepted):** section names are long, and spacing matters (`Map<string,int>` does not match
  `Map<string, int>`). A namespace `A.Outer` with type `Inner` and a type `A.Outer` with nested `Inner` map to
  the same section.
* **Bad (accepted):** a stray non-culture `.json` file in the directory stops startup.
* **Constraint:** renaming or moving a type changes its section. The JSON files must follow.

## Related

* **Story:** #214.
* **Plan:** [docs/plans/web-json-localization.md](../plans/web-json-localization.md).
* **ADR-002 / ADR-003:** scoped to `Nameless.Windows`. ADR-002 kept `ITranslator` over `IStringLocalizer`
  for WPF. This ADR does not supersede them; it makes the opposite choice for `Nameless.Web`, whose hosting
  model is the one `IStringLocalizer` was designed for. `Nameless.Windows` is planned for retirement, at
  which point ADR-002/003 can be deprecated by the owner.
