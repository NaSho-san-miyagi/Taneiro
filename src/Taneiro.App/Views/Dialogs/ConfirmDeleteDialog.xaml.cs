using System.Windows;

namespace Taneiro.App.Views.Dialogs;

public partial class ConfirmDeleteDialog : Window
{
    public ConfirmDeleteDialog(string studySetName)
    {
        InitializeComponent();
        TargetNameTextBlock.Text = studySetName;
    }

    private void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}

