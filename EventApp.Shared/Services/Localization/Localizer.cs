namespace EventApp.Shared.Services.Localization;

/// <summary>
/// Scoped text-lookup helper. The language itself lives on the logged-in user's
/// <c>Language</c> field (same pattern as DarkModeEnabled) - this just reads it back out via
/// AuthState, so components that already re-render on AuthState.OnChange pick up language
/// changes for free.
/// </summary>
public class Localizer
{
    private readonly AuthState _authState;

    public Localizer(AuthState authState)
    {
        _authState = authState;
    }

    public string CurrentLanguage => _authState.CurrentUser?.Language ?? "en";

    public string T(string key) => Translations.Get(CurrentLanguage, key);
}
