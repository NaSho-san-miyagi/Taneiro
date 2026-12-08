using Taneiro.Application.Common;
using Taneiro.Domain.Entities;

namespace Taneiro.App.Services;

/// <summary>
/// 学習セット作成・編集・削除確認ダイアログを表示するサービス。
/// </summary>
public interface IDialogService
{
    Task<bool> ShowCreateStudySetDialogAsync(
        Func<string, string?, Task<Result<StudySet>>> onSaveAsync);

    Task<bool> ShowEditStudySetDialogAsync(
        string initialName,
        string? initialDescription,
        Func<string, string?, Task<Result<StudySet>>> onSaveAsync);

    Task<bool> ShowDeleteConfirmationAsync(string studySetName);
}

