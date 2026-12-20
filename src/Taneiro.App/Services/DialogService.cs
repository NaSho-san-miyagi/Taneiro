using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Taneiro.App.ViewModels.Dialogs;
using Taneiro.App.Views.Dialogs;
using Taneiro.Application.Common;
using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.App.Services;

/// <summary>
/// WPF モーダルウィンドウを用いたダイアログサービス実装。
/// </summary>
public sealed class DialogService : IDialogService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILoggerFactory _loggerFactory;

    public DialogService(IServiceProvider serviceProvider, ILoggerFactory loggerFactory)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
    }

    public Task<bool> ShowCreateStudySetDialogAsync(
        IReadOnlyList<Category> categories,
        Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(onSaveAsync);

        var viewModel = new StudySetEditorViewModel(
            title: "新しい学習セット",
            confirmButtonText: "作成",
            initialName: string.Empty,
            initialDescription: null,
            initialCategoryId: null,
            initialSettings: StudySettings.Default,
            categories: categories,
            onSaveAsync: onSaveAsync,
            logger: _loggerFactory.CreateLogger<StudySetEditorViewModel>());

        return ShowEditorDialogAsync(viewModel);
    }

    public Task<bool> ShowEditStudySetDialogAsync(
        string initialName,
        string? initialDescription,
        Guid? initialCategoryId,
        StudySettings initialSettings,
        IReadOnlyList<Category> categories,
        Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync)
    {
        ArgumentNullException.ThrowIfNull(initialSettings);
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(onSaveAsync);

        var viewModel = new StudySetEditorViewModel(
            title: "学習セットの編集",
            confirmButtonText: "保存",
            initialName: initialName,
            initialDescription: initialDescription,
            initialCategoryId: initialCategoryId,
            initialSettings: initialSettings,
            categories: categories,
            onSaveAsync: onSaveAsync,
            logger: _loggerFactory.CreateLogger<StudySetEditorViewModel>());

        return ShowEditorDialogAsync(viewModel);
    }

    public Task<bool> ShowDeleteConfirmationAsync(
        string targetName,
        string titleMessage = "この学習セットを削除しますか？",
        string detailMessage = "削除したデータは元に戻せません。")
    {
        var dialog = new ConfirmDeleteDialog(targetName, titleMessage, detailMessage)
        {
            Owner = System.Windows.Application.Current?.MainWindow
        };

        var result = dialog.ShowDialog() == true;
        return Task.FromResult(result);
    }

    public Task<bool> ShowCategoryManagerDialogAsync()
    {
        var viewModel = _serviceProvider.GetRequiredService<CategoryManagerViewModel>();
        var dialog = new CategoryManagerDialog(viewModel)
        {
            Owner = System.Windows.Application.Current?.MainWindow
        };

        dialog.ShowDialog();
        return Task.FromResult(viewModel.HasChanges);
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
