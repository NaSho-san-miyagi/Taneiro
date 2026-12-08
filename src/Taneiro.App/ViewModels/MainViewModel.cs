using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Taneiro.App.Navigation;
using Taneiro.App.ViewModels.Pages;

namespace Taneiro.App.ViewModels;

public sealed partial class MainViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private bool _isSidebarCollapsed;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
        _navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;

        _navigationService.NavigateTo<DashboardViewModel>();
    }

    public BaseViewModel? CurrentViewModel => _navigationService.CurrentViewModel;

    public string HeaderTitle => CurrentViewModel?.PageTitle ?? string.Empty;

    public bool IsDashboardSelected => CurrentViewModel is DashboardViewModel;

    public bool IsStudySetsSelected => CurrentViewModel is StudySetsViewModel;

    public bool IsReviewSelected => CurrentViewModel is ReviewViewModel;

    public bool IsAnalyticsSelected => CurrentViewModel is AnalyticsViewModel;

    public bool IsDataManagementSelected => CurrentViewModel is DataManagementViewModel;

    public bool IsSettingsSelected => CurrentViewModel is SettingsViewModel;

    private void OnCurrentViewModelChanged()
    {
        OnPropertyChanged(nameof(CurrentViewModel));
        OnPropertyChanged(nameof(HeaderTitle));
        OnPropertyChanged(nameof(IsDashboardSelected));
        OnPropertyChanged(nameof(IsStudySetsSelected));
        OnPropertyChanged(nameof(IsReviewSelected));
        OnPropertyChanged(nameof(IsAnalyticsSelected));
        OnPropertyChanged(nameof(IsDataManagementSelected));
        OnPropertyChanged(nameof(IsSettingsSelected));
    }

    [RelayCommand]
    private void ToggleSidebar() => IsSidebarCollapsed = !IsSidebarCollapsed;

    [RelayCommand]
    private void NavigateToDashboard() => _navigationService.NavigateTo<DashboardViewModel>();

    [RelayCommand]
    private void NavigateToStudySets() => _navigationService.NavigateTo<StudySetsViewModel>();

    [RelayCommand]
    private void NavigateToReview() => _navigationService.NavigateTo<ReviewViewModel>();

    [RelayCommand]
    private void NavigateToAnalytics() => _navigationService.NavigateTo<AnalyticsViewModel>();

    [RelayCommand]
    private void NavigateToDataManagement() => _navigationService.NavigateTo<DataManagementViewModel>();

    [RelayCommand]
    private void NavigateToSettings() => _navigationService.NavigateTo<SettingsViewModel>();
}
