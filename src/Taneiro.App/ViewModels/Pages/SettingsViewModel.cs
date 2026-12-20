using CommunityToolkit.Mvvm.Input;
using Taneiro.App.Services;

namespace Taneiro.App.ViewModels.Pages;

public sealed partial class SettingsViewModel : BaseViewModel
{
    private readonly IThemeService _themeService;
    private readonly IDialogService _dialogService;

    public SettingsViewModel(IThemeService themeService, IDialogService dialogService)
    {
        _themeService = themeService ?? throw new ArgumentNullException(nameof(themeService));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
    }

    public override string PageTitle => "設定";

    public ThemeMode SelectedTheme => _themeService.CurrentTheme;

    public bool IsLightTheme => SelectedTheme == ThemeMode.Light;

    public bool IsDarkTheme => SelectedTheme == ThemeMode.Dark;

    public override void OnNavigatedTo()
    {
        _themeService.ThemeChanged += OnThemeChanged;
        NotifyThemePropertiesChanged();
    }

    public override void OnNavigatedFrom()
    {
        _themeService.ThemeChanged -= OnThemeChanged;
    }

    [RelayCommand]
    private void ChangeTheme(ThemeMode theme)
    {
        _themeService.SetTheme(theme);
    }

    [RelayCommand]
    private Task OpenCategoryManagerAsync() => _dialogService.ShowCategoryManagerDialogAsync();

    private void OnThemeChanged(ThemeMode _)
    {
        NotifyThemePropertiesChanged();
    }

    private void NotifyThemePropertiesChanged()
    {
        OnPropertyChanged(nameof(SelectedTheme));
        OnPropertyChanged(nameof(IsLightTheme));
        OnPropertyChanged(nameof(IsDarkTheme));
    }
}
