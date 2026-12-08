using Taneiro.App.ViewModels;

namespace Taneiro.App.Navigation;

/// <summary>
/// 画面遷移を管理するナビゲーションサービスのインターフェース。
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// 現在表示中の画面に対応する ViewModel。
    /// </summary>
    BaseViewModel? CurrentViewModel { get; }

    /// <summary>
    /// 表示中の ViewModel が変更されたときに発生します。
    /// </summary>
    event Action? CurrentViewModelChanged;

    /// <summary>
    /// 指定した ViewModel 型に対応する画面へ遷移します。
    /// </summary>
    /// <typeparam name="TViewModel">遷移先の ViewModel 型。</typeparam>
    void NavigateTo<TViewModel>() where TViewModel : BaseViewModel;
}

