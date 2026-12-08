using Microsoft.Extensions.DependencyInjection;
using Taneiro.App.ViewModels;

namespace Taneiro.App.Navigation;

/// <summary>
/// DI コンテナから ViewModel を解決して画面遷移を行うサービス。
/// </summary>
public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private BaseViewModel? _currentViewModel;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <inheritdoc />
    public BaseViewModel? CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            if (ReferenceEquals(_currentViewModel, value))
            {
                return;
            }

            _currentViewModel = value;
            CurrentViewModelChanged?.Invoke();
        }
    }

    /// <inheritdoc />
    public event Action? CurrentViewModelChanged;

    /// <inheritdoc />
    public void NavigateTo<TViewModel>() where TViewModel : BaseViewModel
    {
        // 将来的に画面状態を保持する場合は、ここで型ごとのキャッシュ管理やライフサイクル通知へ拡張可能
        var nextViewModel = _serviceProvider.GetRequiredService<TViewModel>();

        CurrentViewModel?.OnNavigatedFrom();
        CurrentViewModel = nextViewModel;
        nextViewModel.OnNavigatedTo();
    }
}

