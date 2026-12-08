namespace Taneiro.App.Services;

/// <summary>
/// アプリケーション全体のテーマを管理するサービスのインターフェース。
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// 現在適用されているテーマ。
    /// </summary>
    ThemeMode CurrentTheme { get; }

    /// <summary>
    /// テーマが変更されたときに発生します。
    /// </summary>
    event Action<ThemeMode>? ThemeChanged;

    /// <summary>
    /// 指定したテーマをアプリケーション全体へ即時適用します。
    /// </summary>
    void SetTheme(ThemeMode theme);
}

