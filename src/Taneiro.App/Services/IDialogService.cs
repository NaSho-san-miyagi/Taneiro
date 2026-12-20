using Taneiro.App.ViewModels.Dialogs;
using Taneiro.Application.Common;
using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.App.Services;

/// <summary>
/// 学習セット作成・編集・削除確認・カテゴリ管理ダイアログを表示するサービス。
/// </summary>
public interface IDialogService
{
    Task<bool> ShowCreateStudySetDialogAsync(
        IReadOnlyList<Category> categories,
        Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync);

    Task<bool> ShowEditStudySetDialogAsync(
        string initialName,
        string? initialDescription,
        Guid? initialCategoryId,
        StudySettings initialSettings,
        IReadOnlyList<Category> categories,
        Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync);

    Task<bool> ShowDeleteConfirmationAsync(
        string targetName,
        string titleMessage = "この学習セットを削除しますか？",
        string detailMessage = "削除したデータは元に戻せません。");

    Task<bool> ShowCategoryManagerDialogAsync();
}
