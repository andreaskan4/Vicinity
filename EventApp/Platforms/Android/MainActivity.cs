using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;

namespace EventApp;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Android 15+ draws apps edge-to-edge under the status and navigation bars. The web
        // page can't reliably learn those sizes (CSS env(safe-area-inset-*) read as 0 on some
        // devices/emulators, which put the header under the clock and the tab bar under the
        // gesture bar), so reserve the space natively instead - identical on every device.
        // The page also shrinks above the on-screen keyboard because IME insets are included.
        // Behind the bars we show the brand purple, with light icons on top of it.
        Window?.DecorView.SetBackgroundColor(Android.Graphics.Color.ParseColor("#312E81"));

        var content = FindViewById(Android.Resource.Id.Content);
        if (content != null)
        {
            ViewCompat.SetOnApplyWindowInsetsListener(content, new SystemBarInsetsListener());
        }

        if (Window?.DecorView is { } decor && Window is { } window)
        {
            var controller = WindowCompat.GetInsetsController(window, decor);
            controller.AppearanceLightStatusBars = false;
            controller.AppearanceLightNavigationBars = false;
        }
    }

    private sealed class SystemBarInsetsListener : Java.Lang.Object, IOnApplyWindowInsetsListener
    {
        public WindowInsetsCompat? OnApplyWindowInsets(Android.Views.View? v, WindowInsetsCompat? insets)
        {
            if (v == null || insets == null) return insets;
            var types = WindowInsetsCompat.Type.SystemBars() | WindowInsetsCompat.Type.DisplayCutout() | WindowInsetsCompat.Type.Ime();
            var bars = insets.GetInsets(types);
            v.SetPadding(bars.Left, bars.Top, bars.Right, bars.Bottom);
            return WindowInsetsCompat.Consumed;
        }
    }
}
