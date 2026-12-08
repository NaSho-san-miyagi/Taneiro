using System.Windows;
using Taneiro.App.ViewModels.Dialogs;

namespace Taneiro.App.Views.Dialogs;

public partial class StudySetEditorDialog : Window
{
    private readonly StudySetEditorViewModel _viewModel;

    public StudySetEditorDialog(StudySetEditorViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        _viewModel.RequestClose += OnRequestClose;

        Loaded += (_, _) =>
        {
            NameTextBox.Focus();
            NameTextBox.CaretIndex = NameTextBox.Text.Length;
        };
        Closed += (_, _) => _viewModel.RequestClose -= OnRequestClose;
    }

    private void OnRequestClose(bool dialogResult)
    {
        DialogResult = dialogResult;
        Close();
    }
}

