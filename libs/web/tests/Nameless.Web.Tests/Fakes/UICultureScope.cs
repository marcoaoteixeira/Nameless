using System.Globalization;

namespace Nameless.Web.Fakes;

/// <summary>
///     Sets <see cref="CultureInfo.CurrentUICulture"/> and
///     <see cref="CultureInfo.CurrentCulture"/>, restoring both on dispose.
/// </summary>
internal sealed class UICultureScope : IDisposable {
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
    private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

    public UICultureScope(string uiCulture, string? culture = null) {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(uiCulture);
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture ?? uiCulture);
    }

    public void Dispose() {
        CultureInfo.CurrentCulture = _culture;
        CultureInfo.CurrentUICulture = _uiCulture;
    }
}
