using System.Windows;
using Taneiro.App.ViewModels.Dialogs;

namespace Taneiro.App.Views.Dialogs;

public partial class CategoryManagerDialog : Window
{
    private readonly CategoryManagerViewModel _viewModel;

    public CategoryManagerDialog(CategoryManagerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += async (_, _) => await _viewModel.LoadCategoriesAsync();
    }
}

