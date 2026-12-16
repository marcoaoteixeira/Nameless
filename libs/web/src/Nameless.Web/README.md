# Nameless.Web

ASP.NET Core building blocks for Nameless web applications: host
bootstrapping, request correlation, authentication/authorization
helpers, CORS, output caching, rate limiting, request timeouts, OpenAPI
document transformers, health checks, and global exception handling.

## Host features

`WebHostFactory` builds a web `IHost` from `IWebHostFeature` instances
registered through `AppHostFeatureCollectionExtensions`, following the
same feature-composition pattern as `Nameless.Common`'s `HostFactory`.

## Request correlation

`HttpRequestCorrelationMiddleware` assigns/propagates a correlation ID
per request; `HttpRequestCorrelationDelegatingHandler` forwards it on
outgoing `HttpClient` calls, and
`HttpRequestCorrelationLogEventEnricher` attaches it to Serilog log
events. Read it back via `HttpContextExtensions`.

## Authentication

`IAuthenticationBuilder` / `AuthenticationBuilderWrapper` configure JWT
bearer authentication (`JsonWebTokenOptions`).
`AuthorizationForwardingHandler` forwards the current request's
authorization header on outgoing `HttpClient` calls.

## Cross-cutting middleware

- `CorsPolicyOptions` / `CorsPolicyOptionsExtensions` — named CORS policy
  registration.
- `OutputCachePolicyOptions` / `OutputCachePolicyOptionsExtensions` —
  named output-cache policy registration.
- `RateLimiterFeatureOptions` / `RateLimiterPolicyAttribute` — rate
  limiting, including `DefaultSlidingWindowRateLimiterPolicy`.
- `RequestTimeoutPolicyOptions` / `RequestTimeoutServiceCollectionExtensions`
  — per-endpoint request timeouts.
- `GlobalExceptionHandler` — converts unhandled exceptions into a
  consistent error response.

## OpenAPI

`BearerSecuritySchemeDocumentTransformer` and
`HttpQueryOperationDocumentTransformer` enrich the generated OpenAPI
document; `ScalarRegistration` / `ScalarWebApplicationExtensions` expose
a Scalar UI for it.

## Health checks and service discovery

`HealthCheckOptions` / `HealthCheckEntry` register health check entries;
`ServiceDiscoveryRegistration` wires up .NET Aspire-style service
discovery for `HttpClient`.

## Data protection

`AppDataProtectionOptions` configures ASP.NET Core Data Protection key
storage/persistence for the application.

## Localization (JSON files)

`JsonLocalizationWebHostFeature` backs the standard `IStringLocalizer<T>`
with one JSON file per culture, loaded at startup and reloaded when a
file changes. Blazor Server/SSR only. See ADR-004 for the decisions.

It is opt-in. Add it after routing, so the request culture is set before
authorization and endpoints run:

```csharp
var host = WebHostFactory.CreateDefault(args, configureFeatures: features =>
    features.AddAfter<RoutingWebHostFeature>(new JsonLocalizationWebHostFeature()));
```

Configuration (section `JsonLocalization`; all optional):

```json
{
  "JsonLocalization": {
    "FileDirectoryRelativePath": "loc",
    "AutoReload": true,
    "DefaultCulture": "en-US"
  }
}
```

Files live in `FileDirectoryRelativePath` (default: `loc` under the
content root), named after their culture: `en-US.json`, `pt.json`,
`pt-BR.json`. A file for `DefaultCulture` is required. Each file groups
texts by section, and the section is the C#-style full name of the type
given to `IStringLocalizer<T>`:

```razor
@inject IStringLocalizer<Counter> L

<h1>@L["Counter"]</h1>
<p role="status">@L["Current count: {0}", currentCount]</p>
```

`loc/pt-BR.json`:

```json
{
  "MyApp.Components.Pages.Counter": {
    "Counter": "Contador",
    "Current count: {0}": "Contagem atual: {0}"
  }
}
```

Section names:

| Type | Section |
|---|---|
| `MyApp.Pages.Counter` | `MyApp.Pages.Counter` |
| nested `Counter.Internals` | `MyApp.Pages.Counter.Internals` |
| `Map<string, int>` | `MyApp.Pages.Map<string, int>` |
| `Outer<int>.Inner` | `MyApp.Pages.Outer<int>.Inner` |
| `Counter<int?>`, `Counter<int[]>` | `MyApp.Pages.Counter<int?>`, `MyApp.Pages.Counter<int[]>` |

C# keyword aliases are used (`string`, `int`, ...), other type arguments
use their full name, and generic arguments are separated by `", "`
(`Map<string,int>` does not match). Sections and keys are
case-sensitive.

Lookup falls back per key: the request UI culture, its parents, then
`DefaultCulture` and its parents. A key found nowhere returns the key
itself (`ResourceNotFound = true`) and logs a warning. Format arguments
use the request culture.

Behavior to know:

- Startup fails on an invalid file: malformed JSON, wrong shape,
  duplicate keys, comments or trailing commas, or a `.json` file whose
  name is not a culture (for example a stray `schema.json`).
- On reload, an invalid file logs an error and keeps its last good
  content. A new culture file is used for lookups, but it becomes a
  supported request culture only after a restart.
- Options are read once; changing them needs a restart.
- The request culture comes from the query string, the culture cookie
  or `Accept-Language`. In Blazor Server the culture is fixed per circuit
  by the connection request, so use the cookie for a user-chosen culture.
- `InvariantGlobalization=true` (common in slim container images) makes
  every culture invalid, so startup fails.
- To read files from somewhere else (for example embedded resources),
  register an `IFileProvider` with
  `AddKeyedSingleton<IFileProvider>(JsonLocalizationWebHostFeature.FileProviderServiceKey, provider)`.
  Do not use `TryAddKeyedSingleton`: it loses to the default. Providers
  without change notifications disable auto reload.
- Translation files are trusted content. Razor encodes `@L[...]`; never
  render a localized string as `MarkupString`.
