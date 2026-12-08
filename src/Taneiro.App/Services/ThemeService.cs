using System.Windows;

namespace Taneiro.App.Services;

/// <summary>
/// ResourceDictionary の差し替えによりアプリケーション全体のテーマを管理するサービス。
/// </summary>
public sealed class ThemeService : IThemeService
{
    private static readonly IReadOnlyDictionary<ThemeMode, Uri> ThemeUris = new Dictionary<ThemeMode, Uri>
    {
        [ThemeMode.Light] = new("pack://application:,,,/Taneiro.App;component/Resources/Themes/LightTheme.xaml", UriKind.Absolute),
        [ThemeMode.Dark] = new("pack://application:,,,/Taneiro.App;component/Resources/Themes/DarkTheme.xaml", UriKind.Absolute)
    };

    private const string ThemePathMarker = "Resources/Themes/";

    public ThemeMode CurrentTheme { get; private set; } = ThemeMode.Light;

    public event Action<ThemeMode>? ThemeChanged;

    public void SetTheme(ThemeMode theme)
    {
        if (!ThemeUris.TryGetValue(theme, out var themeUri))
        {
            throw new ArgumentOutOfRangeException(nameof(theme), theme, "未対応のテーマが指定されました。");
        }

        var application = System.Windows.Application.Current;
        if (application is null)
        {
            CurrentTheme = theme;
            ThemeChanged?.Invoke(theme);
            return;
        }

        if (application.Dispatcher.CheckAccess())
        {
            ApplyThemeDictionary(application, theme, themeUri);
        }
        else
        {
            application.Dispatcher.Invoke(() => ApplyThemeDictionary(application, theme, themeUri));
        }
    }

    private void ApplyThemeDictionary(System.Windows.Application application, ThemeMode theme, Uri themeUri)
    {
        var mergedDictionaries = application.Resources.MergedDictionaries;
        var newThemeDictionary = new ResourceDictionary { Source = themeUri };

        var existingThemeIndex = -1;
        for (var i = mergedDictionaries.Count - 1; i >= 0; i--)
        {
            var source = mergedDictionaries[i].Source?.OriginalString;
            if (source is not null && source.Contains(ThemePathMarker, StringComparison.OrdinalIgnoreCase))
            {
                if (existingThemeIndex == -1)
                {
                    existingThemeIndex = i;
                }
                else
                {
                    mergedDictionaries.RemoveAt(i);
                    existingThemeIndex--;
                }
            }
        }

        if (existingThemeIndex >= 0)
        {
            mergedDictionaries[existingThemeIndex] = newThemeDictionary;
        }
        else
        {
            mergedDictionaries.Insert(0, newThemeDictionary);
        }

        if (CurrentTheme != theme)
        {
            CurrentTheme = theme;
            ThemeChanged?.Invoke(theme);
        }
    }
}
