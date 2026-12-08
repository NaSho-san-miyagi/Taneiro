using CommunityToolkit.Mvvm.ComponentModel;

namespace Taneiro.App.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    /// <summary>
    /// ヘッダーに表示する画面名。
    /// </summary>
    public virtual string PageTitle => string.Empty;

    /// <summary>
    /// この画面へ遷移したときに呼び出されます。
    /// </summary>
    public virtual void OnNavigatedTo()
    {
    }

    /// <summary>
    /// この画面から別の画面へ遷移するときに呼び出されます。
    /// </summary>
    public virtual void OnNavigatedFrom()
    {
    }
}