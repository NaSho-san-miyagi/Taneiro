using Taneiro.App.ViewModels.Dialogs;
using Taneiro.App.Views.Dialogs;
using Taneiro.Application.Common;
using Taneiro.Domain.Entities;

namespace Taneiro.App.Services;

/// <summary>
/// WPF モーダルウィンドウを用いたダイアログサービス実装。
/// </summary>
public sealed class DialogService : IDialogService
{
    public Task<bool> ShowCreateStudySetDialogAsync(
        Func<string, string?, Task<Result<StudySet>>> onSaveAsync)
    {
        ArgumentNullException.ThrowIfNull(onSaveAsync);

        var viewModel = new StudySetEditorViewModel(
            title: "新しい学習セット",
            confirmButtonText: "作成",
            initialName: string.Empty,
            initialDescription: null,
            onSaveAsync: onSaveAsync);

        return ShowEditorDialogAsync(viewModel);
    }

    public Task<bool> ShowEditStudySetDialogAsync(
        string initialName,
        string? initialDescription,
        Func<string, string?, Task<Result<StudySet>>> onSaveAsync)
    {
        ArgumentNullException.ThrowIfNull(onSaveAsync);

        var viewModel = new StudySetEditorViewModel(
            title: "学習セットの編集",
            confirmButtonText: "保存",
            initialName: initialName,
            initialDescription: initialDescription,
            onSaveAsync: onSaveAsync);

        return ShowEditorDialogAsync(viewModel);
    }

    public Task<bool> ShowDeleteConfirmationAsync(string studySetName)
    {
        var dialog = new ConfirmDeleteDialog(studySetName)
        {
            Owner = System.Windows.Application.Current?.MainWindow
        };

        var result = dialog.ShowDialog() == true;
        return Task.FromResult(result);
    }

    private static Task<bool> ShowEditorDialogAsync(StudySetEditorViewModel viewModel)
    {
        var dialog = new StudySetEditorDialog(viewModel)
        {
            Owner = System.Windows.Application.Current?.MainWindow
        };

        var result = dialog.ShowDialog() == true;
        return Task.FromResult(result);
    }
}

