# Web: JSON-backed `IStringLocalizer` with hot-reload

- Ticket: [#214](https://github.com/marcoaoteixeira/Nameless/issues/214) (brainstorm outcome, 2026-12-16).
- Stack: .NET 11 / ASP.NET Core / Blazor (**Server/SSR only**). Library `Nameless.Web`.
- Agent pair: `backend-developer-dotnet` / `backend-reviewer-dotnet`. No frontend stack.
- Work split: **BACKEND-ONLY, sequential.** Steps in §9.
- UX spec: **not needed.** The library adds no screen; consumers own their text.
- ADR: [ADR-004](../adr/ADR-004-Web-IStringLocalizer-Backed-By-Per-Culture-JSON-Files-Sectioned-By-Type-Name.md), see §11.
- Branch: the current branch `refactor/configuration` has unrelated uncommitted work. Implementation must
  start on its own branch from `main`.
- Reviews: software-architect (design) and qa-engineer (tests), 2026-12-16. Findings consolidated here,
  filtered by the project rule **"simple and safe; no guards for out-of-scope hypotheticals"** (§12 lists
  what was deliberately cut).

## 1. Goal

Let a Blazor Server/SSR app localize text through the standard `IStringLocalizer<T>` while the
translations live in hand-editable JSON files (one per culture) that are loaded at startup and
reloaded on change, instead of `.resx` files.

### Out of scope

- Blazor WebAssembly / Auto render modes (files live on the server).
- MVC `IViewLocalizer` / `IHtmlLocalizer` (not used; they would work through the factory anyway).
- Blazor form validation messages. Classic `DataAnnotationsValidator` does not use
  `IStringLocalizerFactory`; the opt-in `Microsoft.Extensions.Validation.Localization` package would route
  through our factory, but its section/key choice is unverified. README note only.
- Pluralization, ICU MessageFormat, re-rendering Blazor components on reload (new text shows on next render).
- Adding cultures to `SupportedCultures` at runtime (new culture file needs a restart to be selectable).
- Reloading `JsonLocalizationOptions` themselves (read once; restart required).
- High-concurrency guarantees beyond "a reader sees the old or the new snapshot".
- Anything in `Nameless.Windows` (to be retired; ADR-002/003 are **not** precedent).

## 2. Decisions

| # | Decision |
|---|---|
| D0 | `Nameless.Windows` localization is not a pattern to follow or share code with. |
| D1 | Contract is `Microsoft.Extensions.Localization.Abstractions` (`IStringLocalizer`, `IStringLocalizerFactory`, `StringLocalizer<T>`), already in the `Microsoft.AspNetCore.App` shared framework: **no new `PackageReference`** in `Nameless.Web`. `AddLocalization()` is **not** called. |
| D2 | One JSON file per culture in one directory (not recursive). File name = culture name (`pt-BR.json`, `pt.json`); `.json` extension matched case-insensitively; other files ignored. No `neutral.json`. |
| D3 | File shape: `{ "<Section>": { "<Key>": "<Text>" } }`. Root, sections and texts must be object/object/string. `{}` is valid (no sections); an empty file is invalid JSON. Comments and trailing commas are rejected. |
| D4 | Section name = C#-style full type name (§4). It is a **persisted contract**. |
| D5 | Lookup fallback **per key**: `CurrentUICulture` → its parents → `DefaultCulture` → its parents (walk stops at invariant; no culture visited twice). Not found → `LocalizedString(name, name, resourceNotFound: true, searchedLocation: section)` + `Warning` log. |
| D6 | Startup fails on any invalid input. On reload: log `Error`, keep the file's last known-good content. |
| D7 | `IFileProvider` injected as a **keyed** service. Default = `builder.Environment.ContentRootFileProvider`, registered as an **instance** with `TryAddKeyedSingleton`. Apps override it with **`AddKeyedSingleton`** (not `TryAdd…`), before or after the feature. |
| D8 | Feature configures and uses `UseRequestLocalization`: `SupportedCultures`/`SupportedUICultures` = cultures loaded at startup; `DefaultRequestCulture` = `DefaultCulture`; default providers kept (query string, cookie, `Accept-Language`). |
| D9 | Feature always registers with defaults (configuration section optional). |
| D10 | `JsonLocalizationOptions` bound from configuration section `JsonLocalization`. |
| D11 | Sections and keys: ordinal, case-sensitive. Culture names: case-insensitive, normalized to `CultureInfo.Name`. |
| D12 | A key removed on reload disappears from that culture; lookup continues down the D5 chain. |
| D13 | Requested culture not in `SupportedCultures` → ASP.NET Core rules apply (parent if supported, else `DefaultCulture`). E.g. `pt-PT` with only `pt-BR.json` → default; with `pt.json` → `pt`. |
| D14 | A `.json` file whose name is not a culture fails startup. Documented in the README. |
| D15 | Feature is **opt-in**: not added to `CreateDefault()`/`CreateMinimal()`. Apps add it with `AddAfter<RoutingWebHostFeature>(…)`. *(Confirmed by user, 2026-12-16.)* |

## 3. Public surface

Public: options, validator, feature (+ key constant). Everything else `internal`
(`InternalsVisibleTo Nameless.Web.Tests` already exists).

```csharp
namespace Nameless.Web.Localization;

[ConfigurationOptions(SectionKey)]
public sealed class JsonLocalizationOptions {
    public const string SectionKey = "JsonLocalization";
    public string FileDirectoryRelativePath { get; set; } = "loc"; // relative to the keyed IFileProvider root
    public bool AutoReload { get; set; } = true;
    public string DefaultCulture { get; set; } = "en-US";
}

public sealed class JsonLocalizationOptionsValidator : IValidateOptions<JsonLocalizationOptions>;

namespace Nameless.Web.Hosting.Features.Localization;

public class JsonLocalizationWebHostFeature : HostFeature, IWebHostFeature {
    public const string FileProviderServiceKey = "Nameless.Web.Localization.FileProvider";
}
```

Internal: `SectionNameFormatter`, `JsonLocalizationFileParser`, `JsonLocalizationStore`,
`JsonStringLocalizerFactory`, `JsonStringLocalizer`, `Log` (`[LoggerMessage]`).

Validator (pattern: `LuceneOptionsValidator`):
- `FileDirectoryRelativePath`: not null/empty/whitespace, not rooted, no `..` segment.
- `DefaultCulture`: resolves with `CultureInfo.GetCultureInfo(name, predefinedOnly: true)` and is not
  invariant (`Name.Length == 0`).

## 4. Section naming (`SectionNameFormatter.Format(Type)`)

Own implementation (do **not** reuse `TypeExtensions.GetPrettyName()`, which is meant for logs). Golden
tests freeze it.

| Runtime type | Section |
|---|---|
| `MyApp.Pages.Counter` | `MyApp.Pages.Counter` |
| `MyApp.Pages.Counter+Internals` | `MyApp.Pages.Counter.Internals` |
| `MyApp.Pages.Counter<string>` | `MyApp.Pages.Counter<string>` |
| `MyApp.Pages.Map<string, int>` | `MyApp.Pages.Map<string, int>` |
| `MyApp.Pages.Outer<int>+Inner` | `MyApp.Pages.Outer<int>.Inner` |
| `MyApp.Pages.Counter<MyApp.Models.User>` | `MyApp.Pages.Counter<MyApp.Models.User>` |
| `MyApp.Pages.Counter<List<int>>` | `MyApp.Pages.Counter<System.Collections.Generic.List<int>>` |
| `MyApp.Pages.Counter<int?>` | `MyApp.Pages.Counter<int?>` |
| `MyApp.Pages.Counter<int[]>` | `MyApp.Pages.Counter<int[]>` |

Rules:
1. Namespace + `.` (omitted for the global namespace).
2. Nested: `+` → `.`, outermost first.
3. Arity suffix stripped. Type arguments come from the innermost (constructed) type and are distributed to
   each level by its **own** arity (definition's arguments minus the declaring type's).
4. Arguments formatted recursively, joined with `", "`.
5. C# keyword aliases: `bool byte sbyte char decimal double float int uint nint nuint long ulong short
   ushort object string`.
6. `Nullable<T>` → `T?`; arrays → `T[]`, `T[,]`; open generic definition → parameter names (`Foo<T>`);
   tuples have no sugar (`System.ValueTuple<int, string>`); pointer/by-ref → `ArgumentException`.

README documents: spacing matters (`Map<string,int>` will not match), and namespace `A.Outer` + type `Inner`
collides with type `A.Outer` + nested `Inner` (accepted).

`Create(string baseName, string location)` → section = `baseName`; `location` ignored.

## 5. Parser (`JsonLocalizationFileParser`)

- `JsonDocument.Parse(stream, new JsonDocumentOptions { AllowDuplicateProperties = false,
  CommentHandling = JsonCommentHandling.Disallow, AllowTrailingCommas = false })` — verified on .NET 11.
- Walk `ValueKind` explicitly (object / object / string). Errors name file, section and key.
- Dictionaries built with `StringComparer.Ordinal` (D11). UTF-8 BOM accepted.

## 6. Store (`JsonLocalizationStore`)

Singleton. Owns no `IFileProvider` (never disposes it). Constructor does the initial load, so any
resolution yields a loaded store.

**Initial load**
1. If `AutoReload`: register `ChangeToken.OnChange(() => provider.Watch($"{dir}/*.json"), OnChange)`
   **before** scanning (a spurious extra reload is harmless). `dir` trimmed of leading/trailing `/` `\`. If
   the first token has `ActiveChangeCallbacks == false` (e.g. embedded provider) → `Information` log, no
   watch.
2. `GetDirectoryContents(dir)`; missing → error.
3. For each `*.json`: culture from file name (`predefinedOnly: true`, invariant rejected), keyed by
   `CultureInfo.Name`; two files mapping to the same culture → error; parse (§5).
4. `DefaultCulture` file must exist.
5. Publish snapshot; capture `StartupCultures` (immutable, used by D8).

Any error → exception naming the file and reason (D6).

**Snapshot**: immutable `culture → section → key → text`, held in a `volatile` field; one reference swap per
publish. Readers never lock.

**Reload** (when watching)
- `OnChange` only re-arms one debounce timer: `ITimer` from the injected `TimeProvider`
  (`timer.Change(250 ms, Infinite)`; 250 ms = internal constant, internal ctor parameter for tests).
- Timer callback runs the reload inside `lock (_reloadGate)` (writer-only; keeps scan→publish order) and a
  **catch-all**: any unexpected exception → `Error`, current snapshot kept. Nothing escapes the callback.
- Re-scan the directory, re-parse every file. Per file: success → replace its cache entry; failure
  (`JsonException`, `IOException`, invalid name, duplicate culture) → `Error`, keep last good.
- File removed → culture dropped, except the `DefaultCulture` file (kept + `Error`).
- New file → loaded and used for lookups; not added to `SupportedCultures`.
- Logs contain file name and reason only, never translation text.

**Dispose**: set `disposed`, dispose the `OnChange` registration, dispose the timer. Reload checks
`disposed` before publishing.

## 7. Lookup (`JsonStringLocalizerFactory`, `JsonStringLocalizer`)

- Factory caches one localizer per section (`ConcurrentDictionary`). `Create(Type)` → §4;
  `Create(baseName, location)` → `baseName`.
- Localizer reads the current snapshot on every call.
- `this[name]`: D5 chain, first hit wins. Empty-string text is a hit.
- `this[name, args]`: then `string.Format(CultureInfo.CurrentCulture, value, args)`; `FormatException`
  propagates (same as `ResourceManagerStringLocalizer`). Missing key formats the name.
- `GetAllStrings(false)`: only `CurrentUICulture`'s file. `GetAllStrings(true)`: whole chain, most specific
  wins.
- Null `name` → `ArgumentNullException`.

## 8. Feature (`JsonLocalizationWebHostFeature`)

`Register`:
1. `RegisterConfigurationOptions<JsonLocalizationOptions, JsonLocalizationOptionsValidator>(configuration)`.
2. `TryAddKeyedSingleton<IFileProvider>(FileProviderServiceKey, builder.Environment.ContentRootFileProvider)`
   (instance: container does not dispose it).
3. `TryAddSingleton(TimeProvider.System)`, `TryAddSingleton<JsonLocalizationStore>`,
   `TryAddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>`,
   `TryAdd(Singleton(typeof(IStringLocalizer<>), typeof(StringLocalizer<>)))`.
4. `IConfigureOptions<RequestLocalizationOptions>` from `store.StartupCultures` and `DefaultCulture` (D8).

`Use`: resolve the store (eager load; errors flow through `WebHostFactory.Build`'s log/dispose/rethrow),
then `app.UseRequestLocalization()`.

Placement: `AddAfter<RoutingWebHostFeature>` (Microsoft middleware order: after routing, before CORS/auth).

## 9. Steps (TDD, each green before the next)

1. **Test infra.** `Nameless.Web.Tests` references `Nameless.Testing.Tools`, `Moq`,
   `Microsoft.Extensions.TimeProvider.Testing`, `Microsoft.AspNetCore.TestHost` (add to
   `Directory.Packages.props`). Helpers: in-memory `IFileProvider` fake whose `Watch` returns a **fresh**
   firable token each call; `UICultureScope : IDisposable` (sets/restores `CurrentCulture` and
   `CurrentUICulture`); simple `ILogger` capture (list of level + message). Remove `--ignore-exit-code 8`.
2. `SectionNameFormatter`.
3. Options + validator + binding.
4. Parser.
5. Store initial load.
6. Localizer + factory.
7. Reload.
8. Feature.
9. Integration (`PhysicalFileProvider`, TestServer).
10. Docs: `Nameless.Web/README.md`, `CHANGELOG.md`.

## 10. Test cases

All `[UnitTest]` unless marked. `[Theory]` where rows share a shape.

**SectionNameFormatter**
- Every §4 table row → exact string (global-namespace fixture type included).
- Arity distribution: `Outer<int>.Inner<string, bool>`, `Outer.Inner<int>`.
- Keyword aliases as argument and as root type.
- `typeof(Foo<>)` → `Foo<T>`; `int[,]`; `ValueTuple`; pointer → `ArgumentException`; `null` → `ArgumentNullException`.

**Options / validator**
- Defaults valid. Directory: null, `""`, `" "`, rooted, `..` → fail. Culture: `""`, `xx-YY`, `en_US` → fail;
  `pt`, `pt-BR` → ok.
- Binding from in-memory `JsonLocalization` section (D10).

**Parser**
- Valid file; `{}`; empty section.
- Empty file, truncated JSON → error naming the file.
- Wrong shapes (array root, section string, text number, text `null`) → error.
- Duplicate section, duplicate key → error.
- Comments / trailing comma → error. BOM → ok. Empty-string text preserved. Keys differing by case are distinct.

**Store load**
- Several culture files → snapshot. Non-JSON files ignored. `.JSON` extension accepted.
- Invalid names (`foo.json`, `en_US.json`, `neutral.json`) → error. `pt-br.json` → `pt-BR`; `pt-br.json` +
  `pt-BR.json` → error.
- Missing directory, missing `DefaultCulture` file, one malformed file → error naming the file.
- `AutoReload = false` → `Watch` never called. Provider without active callbacks → `Information`, no throw.

**Localizer / factory**
- Exact culture hit. Per-key fallback `pt-BR` → `pt` → `en-US` → `en`. Culture without file (`fr-FR`) →
  default. Invariant `CurrentUICulture` → default. `DefaultCulture` already in chain → correct value.
- Missing key → name, `ResourceNotFound`, `SearchedLocation == section`, one `Warning`.
- Args formatted with `CurrentCulture` (≠ `CurrentUICulture`); missing key formats the name; bad format →
  `FormatException`.
- `GetAllStrings(false|true)`; unknown section → empty.
- `Create(Type)` and `Create(baseName, _)` for the same section → same instance. Same localizer sees a
  reloaded value.

**Reload** (`FakeTimeProvider`)
- Fire, advance < 250 ms → unchanged; past it → reloaded. Burst of 3 fires → one re-scan.
- Malformed `pt.json` + changed `en-US.json` → `pt` keeps old text, `en-US` updated, one `Error`.
- `CreateReadStream` throws `IOException` → last good kept. Fixed file + new fire → recovered.
- Key removed → falls back down the chain (D12).
- `pt.json` deleted → `pt` falls to default; default file deleted → kept + `Error`.
- New `es.json` → lookups work.
- `GetDirectoryContents` throws during reload → snapshot unchanged, `Error`, no exception escapes.
- Dispose → later fire does nothing; double dispose safe.

**Feature**
- Resolves `JsonStringLocalizerFactory` and `StringLocalizer<T>` (D1).
- Keyed provider: default is `ContentRootFileProvider`; app `AddKeyedSingleton` before and after the
  feature → store reads the app's provider.
- `RequestLocalizationOptions`: supported cultures = startup cultures, default = `DefaultCulture`, default
  providers kept; new culture after reload not added.
- Invalid options / missing default file → host build throws.

**Integration** (`[IntegrationTest]`)
- `PhysicalFileProvider` on a unique temp dir, short debounce: rewrite file → new value, polled with a 10 s
  ceiling (no `Thread.Sleep`); cleanup in `finally`.
- TestServer with a minimal endpoint returning `L["Key"]`: `Accept-Language: pt-BR` → Portuguese; culture
  cookie overrides `Accept-Language`; unsupported `fr-FR` → default.

## 11. ADR-004

Title: *"Nameless.Web localizes through `IStringLocalizer` backed by per-culture JSON files sectioned by
C#-style full type name"*. Status Accepted, scoped to `Nameless.Web`; does not supersede ADR-002/003
(their deprecation is the owner's call when `Nameless.Windows` is retired). Decides: D1, D2/D3/D11 (format),
§4 as a frozen contract, D5, D6, D7. Alternatives: `.resx`, flat `"Section.Key"` keys, single file nested
by culture, third-party JSON localizer package.

## 12. Review findings deliberately not adopted (over-engineering filter)

- Concurrent-reader "torn snapshot" stress test; "visit each culture once" counting test (value assert kept).
- Single-flight running/pending flags — replaced by a plain writer `lock`.
- Retrying `IOException` with re-armed debounce; skipping unchanged files by `LastModified`/`Length`
  (next save re-triggers reload).
- De-duplicating missing-key warnings; `CompositeFormat` argument-count warning at load.
- Special exception for `InvariantGlobalization=true` (README note only).
- Public-surface fitness test; `AddLocalization()`-after test; "app `TryAdd` after feature" test
  (documented instead: override with `AddKeyedSingleton`).
- Directory deleted during reload; atomic-rename save integration test; cross-task culture isolation test.
- `FakeLogger` package (simple capture instead).

## 13. README notes

File layout + JSON example + Blazor `@inject IStringLocalizer<T>` example; section naming rules and pitfalls
(§4); feature placement (`AddAfter<RoutingWebHostFeature>`); Blazor Server culture is fixed per circuit by
the `/_blazor` request (cookie / `Accept-Language`, not `?culture=`) — use the cookie provider for
user-chosen culture; override the file provider with `AddKeyedSingleton`; non-culture `.json` files break
startup; options are read once; `InvariantGlobalization=true` makes every culture fail; translation files are
trusted content — never render them as `MarkupString`.

## 14. Open points

- None. O1 closed (D15 confirmed). D12 follows the normal D5 chain unless the user says otherwise.
