using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Taneiro.Application.Common;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.App.ViewModels.Dialogs;

public sealed record CategoryOptionItem(Guid? Id, string DisplayName);

public sealed record QuestionOrderOptionItem(QuestionOrder Value, string DisplayName);

public sealed record StudySetEditorSaveRequest(
    string Name,
    string? Description,
    Guid? CategoryId,
    StudySettings Settings);

public sealed partial class StudySetEditorViewModel : ObservableObject
{
    private readonly Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> _onSaveAsync;
    private readonly ILogger? _logger;

    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private CategoryOptionItem _selectedCategory;

    [ObservableProperty]
    private string _defaultQuestionCountText;

    [ObservableProperty]
    private QuestionOrderOptionItem _selectedQuestionOrder;

    [ObservableProperty]
    private bool _hasTimeLimit;

    [ObservableProperty]
    private string _timeLimitSecondsText;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNameError))]
    private string? _nameError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDescriptionError))]
    private string? _descriptionError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasQuestionCountError))]
    private string? _questionCountError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasTimeLimitError))]
    private string? _timeLimitError;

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
        Guid? initialCategoryId,
        StudySettings initialSettings,
        IReadOnlyList<Category> categories,
        Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync,
        ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(initialSettings);
        ArgumentNullException.ThrowIfNull(categories);

        Title = title;
        ConfirmButtonText = confirmButtonText;
        _name = initialName;
        _description = initialDescription;
        _onSaveAsync = onSaveAsync ?? throw new ArgumentNullException(nameof(onSaveAsync));
        _logger = logger;

        var categoryOptions = new List<CategoryOptionItem>
        {
            new(null, "未設定")
        };
        foreach (var category in categories)
        {
            categoryOptions.Add(new CategoryOptionItem(category.Id, category.Name));
        }

        CategoryOptions = categoryOptions;
        _selectedCategory = categoryOptions.FirstOrDefault(x => x.Id == initialCategoryId) ?? categoryOptions[0];

        QuestionOrderOptions =
        [
            new(QuestionOrder.Sequential, "順番"),
            new(QuestionOrder.Random, "ランダム")
        ];
        _selectedQuestionOrder = QuestionOrderOptions.FirstOrDefault(x => x.Value == initialSettings.QuestionOrder)
            ?? QuestionOrderOptions[0];

        _defaultQuestionCountText = initialSettings.DefaultQuestionCount.ToString();
        _hasTimeLimit = initialSettings.TimeLimitSeconds.HasValue;
        _timeLimitSecondsText = initialSettings.TimeLimitSeconds?.ToString() ?? string.Empty;
    }

    public string Title { get; }

    public string ConfirmButtonText { get; }

    public IReadOnlyList<CategoryOptionItem> CategoryOptions { get; }

    public IReadOnlyList<QuestionOrderOptionItem> QuestionOrderOptions { get; }

    public bool HasNameError => !string.IsNullOrEmpty(NameError);

    public bool HasDescriptionError => !string.IsNullOrEmpty(DescriptionError);

    public bool HasQuestionCountError => !string.IsNullOrEmpty(QuestionCountError);

    public bool HasTimeLimitError => !string.IsNullOrEmpty(TimeLimitError);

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

    partial void OnDefaultQuestionCountTextChanged(string value)
    {
        QuestionCountError = null;
        SaveError = null;
    }

    partial void OnHasTimeLimitChanged(bool value)
    {
        TimeLimitError = null;
        SaveError = null;
        if (!value)
        {
            TimeLimitSecondsText = string.Empty;
        }
    }

    partial void OnTimeLimitSecondsTextChanged(string value)
    {
        TimeLimitError = null;
        SaveError = null;
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private async Task SaveAsync()
    {
        if (!TryBuildValidatedSettings(out var settings))
        {
            return;
        }

        IsSaving = true;
        SaveError = null;

        try
        {
            var request = new StudySetEditorSaveRequest(
                Name,
                Description,
                SelectedCategory.Id,
                settings!);

            var result = await _onSaveAsync(request);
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
        catch (OperationCanceledException)
        {
            // キャンセル時はダイアログを閉じずにそのまま待機する
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "学習セットの保存中に予期しないエラーが発生しました。");
            SaveError = "学習セットの保存に失敗しました。しばらくしてから再度お試しください。";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private bool TryBuildValidatedSettings(out StudySettings? settings)
    {
        NameError = null;
        DescriptionError = null;
        QuestionCountError = null;
        TimeLimitError = null;
        settings = null;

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

        if (!int.TryParse(DefaultQuestionCountText?.Trim(), out var questionCount)
            || questionCount < StudySettings.MinQuestionCount
            || questionCount > StudySettings.MaxQuestionCount)
        {
            QuestionCountError = $"デフォルト出題数は{StudySettings.MinQuestionCount}〜{StudySettings.MaxQuestionCount}の整数で入力してください。";
            isValid = false;
        }

        int? timeLimitSeconds = null;
        if (HasTimeLimit)
        {
            if (!int.TryParse(TimeLimitSecondsText?.Trim(), out var parsedSeconds)
                || parsedSeconds < StudySettings.MinTimeLimitSeconds
                || parsedSeconds > StudySettings.MaxTimeLimitSeconds)
            {
                TimeLimitError = $"制限時間は{StudySettings.MinTimeLimitSeconds}〜{StudySettings.MaxTimeLimitSeconds}秒の整数で入力してください。";
                isValid = false;
            }
            else
            {
                timeLimitSeconds = parsedSeconds;
            }
        }

        if (!isValid)
        {
            return false;
        }

        try
        {
            settings = new StudySettings(questionCount, SelectedQuestionOrder.Value, timeLimitSeconds);
            return true;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            SaveError = ex.Message;
            return false;
        }
    }
}
