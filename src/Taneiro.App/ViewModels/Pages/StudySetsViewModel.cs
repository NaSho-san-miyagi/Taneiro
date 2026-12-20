using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using Taneiro.App.Services;
using Taneiro.Application.Common;
using Taneiro.Application.UseCases.Categories;
using Taneiro.Application.UseCases.StudySets;
using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.App.ViewModels.Pages;

public sealed partial class StudySetsViewModel : BaseViewModel
{
    private readonly CreateStudySetUseCase _createStudySetUseCase;
    private readonly GetStudySetsUseCase _getStudySetsUseCase;
    private readonly GetStudySetByIdUseCase _getStudySetByIdUseCase;
    private readonly UpdateStudySetUseCase _updateStudySetUseCase;
    private readonly UpdateStudySetCategoryUseCase _updateStudySetCategoryUseCase;
    private readonly UpdateStudySetSettingsUseCase _updateStudySetSettingsUseCase;
    private readonly DeleteStudySetUseCase _deleteStudySetUseCase;
    private readonly GetCategoriesUseCase _getCategoriesUseCase;
    private readonly IDialogService _dialogService;
    private readonly ILogger<StudySetsViewModel> _logger;

    private CancellationTokenSource? _loadCts;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    [NotifyPropertyChangedFor(nameof(ShowContentList))]
    [NotifyPropertyChangedFor(nameof(CanExecuteActions))]
    [NotifyCanExecuteChangedFor(nameof(LoadStudySetsCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(CreateStudySetCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditStudySetCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteStudySetCommand))]
    [NotifyCanExecuteChangedFor(nameof(ManageCategoriesCommand))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanExecuteActions))]
    [NotifyCanExecuteChangedFor(nameof(LoadStudySetsCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(CreateStudySetCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditStudySetCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteStudySetCommand))]
    [NotifyCanExecuteChangedFor(nameof(ManageCategoriesCommand))]
    private bool _isOperating;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    [NotifyPropertyChangedFor(nameof(ShowContentList))]
    private bool _hasError;

    [ObservableProperty]
    private string? _errorMessage;

    public StudySetsViewModel(
        CreateStudySetUseCase createStudySetUseCase,
        GetStudySetsUseCase getStudySetsUseCase,
        GetStudySetByIdUseCase getStudySetByIdUseCase,
        UpdateStudySetUseCase updateStudySetUseCase,
        UpdateStudySetCategoryUseCase updateStudySetCategoryUseCase,
        UpdateStudySetSettingsUseCase updateStudySetSettingsUseCase,
        DeleteStudySetUseCase deleteStudySetUseCase,
        GetCategoriesUseCase getCategoriesUseCase,
        IDialogService dialogService,
        ILogger<StudySetsViewModel> logger)
    {
        _createStudySetUseCase = createStudySetUseCase ?? throw new ArgumentNullException(nameof(createStudySetUseCase));
        _getStudySetsUseCase = getStudySetsUseCase ?? throw new ArgumentNullException(nameof(getStudySetsUseCase));
        _getStudySetByIdUseCase = getStudySetByIdUseCase ?? throw new ArgumentNullException(nameof(getStudySetByIdUseCase));
        _updateStudySetUseCase = updateStudySetUseCase ?? throw new ArgumentNullException(nameof(updateStudySetUseCase));
        _updateStudySetCategoryUseCase = updateStudySetCategoryUseCase ?? throw new ArgumentNullException(nameof(updateStudySetCategoryUseCase));
        _updateStudySetSettingsUseCase = updateStudySetSettingsUseCase ?? throw new ArgumentNullException(nameof(updateStudySetSettingsUseCase));
        _deleteStudySetUseCase = deleteStudySetUseCase ?? throw new ArgumentNullException(nameof(deleteStudySetUseCase));
        _getCategoriesUseCase = getCategoriesUseCase ?? throw new ArgumentNullException(nameof(getCategoriesUseCase));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public override string PageTitle => "学習セット";

    public ObservableCollection<StudySetItemViewModel> StudySets { get; } = [];

    public bool IsEmpty => !IsLoading && !HasError && StudySets.Count == 0;

    public bool ShowContentList => !IsLoading && !HasError && StudySets.Count > 0;

    public bool CanExecuteActions => !IsLoading && !IsOperating;

    public override void OnNavigatedTo()
    {
        _ = LoadStudySetsAsync();
    }

    public override void OnNavigatedFrom()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = null;
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task LoadStudySetsAsync()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        var cancellationToken = _loadCts.Token;

        IsLoading = true;
        HasError = false;
        ErrorMessage = null;

        try
        {
            var items = await _getStudySetsUseCase.ExecuteAsync(cancellationToken);

            StudySets.Clear();
            foreach (var item in items)
            {
                StudySets.Add(new StudySetItemViewModel(item));
            }

            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(ShowContentList));
        }
        catch (OperationCanceledException)
        {
            // 画面離脱等によるキャンセルはエラー扱いしない
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "学習セット一覧の取得に失敗しました。");
            HasError = true;
            ErrorMessage = "学習セットの読み込みに失敗しました。再度お試しください。";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private Task ReloadAsync() => LoadStudySetsAsync();

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task ManageCategoriesAsync()
    {
        var changed = await _dialogService.ShowCategoryManagerDialogAsync();
        if (changed)
        {
            await LoadStudySetsAsync();
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task CreateStudySetAsync()
    {
        IReadOnlyList<Category> categories;
        IsOperating = true;
        try
        {
            categories = await _getCategoriesUseCase.ExecuteAsync();
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "カテゴリ一覧の取得に失敗しました。");
            HasError = true;
            ErrorMessage = "カテゴリ情報の読み込みに失敗しました。再度お試しください。";
            return;
        }
        finally
        {
            IsOperating = false;
        }

        var saved = await _dialogService.ShowCreateStudySetDialogAsync(
            categories,
            async request =>
            {
                var createResult = await _createStudySetUseCase.ExecuteAsync(
                    new CreateStudySetInput(request.Name, request.Description));
                if (!createResult.IsSuccess || createResult.Value is null)
                {
                    return createResult;
                }

                var createdId = createResult.Value.Id;
                Result<StudySet> finalResult = createResult;

                if (request.CategoryId.HasValue)
                {
                    var categoryResult = await _updateStudySetCategoryUseCase.ExecuteAsync(
                        createdId,
                        request.CategoryId);
                    if (!categoryResult.IsSuccess)
                    {
                        return categoryResult;
                    }

                    finalResult = categoryResult;
                }

                if (request.Settings != StudySettings.Default)
                {
                    var settingsResult = await _updateStudySetSettingsUseCase.ExecuteAsync(
                        new UpdateStudySetSettingsInput(
                            createdId,
                            request.Settings.DefaultQuestionCount,
                            request.Settings.QuestionOrder,
                            request.Settings.TimeLimitSeconds));
                    if (!settingsResult.IsSuccess)
                    {
                        return settingsResult;
                    }

                    finalResult = settingsResult;
                }

                return finalResult;
            });

        if (saved)
        {
            await LoadStudySetsAsync();
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task EditStudySetAsync(StudySetItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        IsOperating = true;
        StudySet? target;
        IReadOnlyList<Category> categories;

        try
        {
            target = await _getStudySetByIdUseCase.ExecuteAsync(item.Id);
            categories = await _getCategoriesUseCase.ExecuteAsync();
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "編集対象の学習セット取得に失敗しました。StudySetId: {StudySetId}", item.Id);
            HasError = true;
            ErrorMessage = "学習セットの取得に失敗しました。再度お試しください。";
            return;
        }
        finally
        {
            IsOperating = false;
        }

        if (target is null)
        {
            HasError = true;
            ErrorMessage = "対象の学習セットが見つかりませんでした。一覧を再読み込みしてください。";
            return;
        }

        var updated = await _dialogService.ShowEditStudySetDialogAsync(
            target.Name,
            target.Description,
            target.CategoryId,
            target.Settings,
            categories,
            async request =>
            {
                var updateResult = await _updateStudySetUseCase.ExecuteAsync(
                    new UpdateStudySetInput(target.Id, request.Name, request.Description));
                if (!updateResult.IsSuccess)
                {
                    return updateResult;
                }

                var categoryResult = await _updateStudySetCategoryUseCase.ExecuteAsync(
                    target.Id,
                    request.CategoryId);
                if (!categoryResult.IsSuccess)
                {
                    return categoryResult;
                }

                return await _updateStudySetSettingsUseCase.ExecuteAsync(
                    new UpdateStudySetSettingsInput(
                        target.Id,
                        request.Settings.DefaultQuestionCount,
                        request.Settings.QuestionOrder,
                        request.Settings.TimeLimitSeconds));
            });

        if (updated)
        {
            await LoadStudySetsAsync();
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task DeleteStudySetAsync(StudySetItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var confirmed = await _dialogService.ShowDeleteConfirmationAsync(item.Name);
        if (!confirmed)
        {
            return;
        }

        IsOperating = true;
        var shouldReload = false;

        try
        {
            var result = await _deleteStudySetUseCase.ExecuteAsync(item.Id);
            if (!result.IsSuccess)
            {
                HasError = true;
                ErrorMessage = result.ErrorKind == OperationErrorKind.NotFound
                    ? "対象の学習セットが見つかりませんでした。一覧を再読み込みしてください。"
                    : result.ErrorMessage ?? "学習セットの削除に失敗しました。";
                return;
            }

            shouldReload = true;
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "学習セットの削除に失敗しました。StudySetId: {StudySetId}", item.Id);
            HasError = true;
            ErrorMessage = "学習セットの削除に失敗しました。再度お試しください。";
            return;
        }
        finally
        {
            IsOperating = false;
        }

        if (shouldReload)
        {
            await LoadStudySetsAsync();
        }
    }
}
