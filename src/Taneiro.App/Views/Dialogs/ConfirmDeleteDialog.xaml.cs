using System.Windows;

namespace Taneiro.App.Views.Dialogs;

public partial class ConfirmDeleteDialog : Window
{
    public ConfirmDeleteDialog(
        string targetName,
        string titleMessage = "この学習セットを削除しますか？",
        string detailMessage = "削除したデータは元に戻せません。")
    {
        InitializeComponent();
        TargetNameTextBlock.Text = targetName;
        TitleTextBlock.Text = titleMessage;
        DetailTextBlock.Text = detailMessage;
    }

    private void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
