using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Taneiro.Application.Common;
using Taneiro.Domain.Entities;

namespace Taneiro.App.ViewModels.Dialogs;

public sealed partial class StudySetEditorViewModel : ObservableObject
{
    private readonly Func<string, string?, Task<Result<StudySet>>> _onSaveAsync;

    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNameError))]
    private string? _nameError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDescriptionError))]
    private string? _descriptionError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSaveError))]
    private string? _saveError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanInteract))]
    private bool _isSaving;

    public StudySetEditorViewModel(
        string title,
        string confirmButtonText,
        string initialName,
        string? initialDescription,
        Func<string, string?, Task<Result<StudySet>>> onSaveAsync)
    {
        Title = title;
        ConfirmButtonText = confirmButtonText;
        _name = initialName;
        _description = initialDescription;
        _onSaveAsync = onSaveAsync ?? throw new ArgumentNullException(nameof(onSaveAsync));
    }

    public string Title { get; }

    public string ConfirmButtonText { get; }

    public bool HasNameError => !string.IsNullOrEmpty(NameError);

    public bool HasDescriptionError => !string.IsNullOrEmpty(DescriptionError);

    public bool HasSaveError => !string.IsNullOrEmpty(SaveError);

    public bool CanInteract => !IsSaving;

    public event Action<bool>? RequestClose;

    partial void OnNameChanged(string value)
    {
        NameError = null;
        SaveError = null;
    }

    partial void OnDescriptionChanged(string? value)
    {
        DescriptionError = null;
        SaveError = null;
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private async Task SaveAsync()
    {
        if (!ValidateFields())
        {
            return;
        }

        IsSaving = true;
        SaveError = null;

        try
        {
            var result = await _onSaveAsync(Name, Description);
            if (result.IsSuccess)
            {
                RequestClose?.Invoke(true);
                return;
            }

            if (result.ErrorKind == OperationErrorKind.Validation)
            {
                SaveError = result.ErrorMessage ?? "入力内容を確認してください。";
                return;
            }

            SaveError = result.ErrorMessage ?? "保存に失敗しました。";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private bool ValidateFields()
    {
        NameError = null;
        DescriptionError = null;

        var isValid = true;

        if (string.IsNullOrWhiteSpace(Name))
        {
            NameError = "学習セット名は必須です。";
            isValid = false;
        }
        else if (Name.Trim().Length > StudySet.NameMaxLength)
        {
            NameError = $"学習セット名は{StudySet.NameMaxLength}文字以内で入力してください。";
            isValid = false;
        }

        if (!string.IsNullOrWhiteSpace(Description) && Description.Trim().Length > StudySet.DescriptionMaxLength)
        {
            DescriptionError = $"説明は{StudySet.DescriptionMaxLength}文字以内で入力してください。";
            isValid = false;
        }

        return isValid;
    }
}

