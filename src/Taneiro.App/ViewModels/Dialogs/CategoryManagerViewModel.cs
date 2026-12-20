using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using Taneiro.App.Services;
using Taneiro.Application.UseCases.Categories;
using Taneiro.Domain.Entities;

namespace Taneiro.App.ViewModels.Dialogs;

public sealed partial class CategoryItemViewModel : ObservableObject
{
    public CategoryItemViewModel(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        Id = category.Id;
        Name = category.Name;
        IsSystem = category.IsSystem;
        SortOrder = category.SortOrder;
        KindLabel = category.IsSystem ? "標準" : "独自";
        SortOrderLabel = $"表示順: {category.SortOrder}";
    }

    public Guid Id { get; }

    public string Name { get; }

    public bool IsSystem { get; }

    public bool CanModify => !IsSystem;

    public int SortOrder { get; }

    public string KindLabel { get; }

    public string SortOrderLabel { get; }

    [ObservableProperty]
    private bool _isEditing;
}

public sealed partial class CategoryManagerViewModel : ObservableObject
{
    private readonly GetCategoriesUseCase _getCategoriesUseCase;
    private readonly CreateCategoryUseCase _createCategoryUseCase;
    private readonly UpdateCategoryUseCase _updateCategoryUseCase;
    private readonly DeleteCategoryUseCase _deleteCategoryUseCase;
    private readonly IDialogService _dialogService;
    private readonly ILogger<CategoryManagerViewModel> _logger;

    [ObservableProperty]
    private string _newCategoryName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNewCategoryError))]
    private string? _newCategoryError;

    [ObservableProperty]
    private string _editingCategoryName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasEditCategoryError))]
    private string? _editCategoryError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanInteract))]
    [NotifyCanExecuteChangedFor(nameof(AddCategoryCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(BeginEditCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveEditCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCategoryCommand))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanInteract))]
    [NotifyCanExecuteChangedFor(nameof(AddCategoryCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(BeginEditCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveEditCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCategoryCommand))]
    private bool _isOperating;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasStatusMessage))]
    private string? _statusMessage;

    private Guid? _editingCategoryId;

    public CategoryManagerViewModel(
        GetCategoriesUseCase getCategoriesUseCase,
        CreateCategoryUseCase createCategoryUseCase,
        UpdateCategoryUseCase updateCategoryUseCase,
        DeleteCategoryUseCase deleteCategoryUseCase,
        IDialogService dialogService,
        ILogger<CategoryManagerViewModel> logger)
    {
        _getCategoriesUseCase = getCategoriesUseCase ?? throw new ArgumentNullException(nameof(getCategoriesUseCase));
        _createCategoryUseCase = createCategoryUseCase ?? throw new ArgumentNullException(nameof(createCategoryUseCase));
        _updateCategoryUseCase = updateCategoryUseCase ?? throw new ArgumentNullException(nameof(updateCategoryUseCase));
        _deleteCategoryUseCase = deleteCategoryUseCase ?? throw new ArgumentNullException(nameof(deleteCategoryUseCase));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public ObservableCollection<CategoryItemViewModel> Categories { get; } = [];

    public bool HasNewCategoryError => !string.IsNullOrEmpty(NewCategoryError);

    public bool HasEditCategoryError => !string.IsNullOrEmpty(EditCategoryError);

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool HasStatusMessage => !string.IsNullOrEmpty(StatusMessage);

    public bool CanInteract => !IsLoading && !IsOperating;

    public bool HasChanges { get; private set; }

    partial void OnNewCategoryNameChanged(string value)
    {
        NewCategoryError = null;
    }

    partial void OnEditingCategoryNameChanged(string value)
    {
        EditCategoryError = null;
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    public async Task LoadCategoriesAsync()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var items = await _getCategoriesUseCase.ExecuteAsync();
            Categories.Clear();
            foreach (var item in items)
            {
                Categories.Add(new CategoryItemViewModel(item));
            }
            _editingCategoryId = null;
        }
        catch (OperationCanceledException)
        {
            // キャンセル時はエラー表示しない
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "カテゴリ一覧の取得に失敗しました。");
            ErrorMessage = "カテゴリ一覧の読み込みに失敗しました。再度お試しください。";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ReloadAsync() => LoadCategoriesAsync();

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private async Task AddCategoryAsync()
    {
        NewCategoryError = null;
        ErrorMessage = null;
        StatusMessage = null;

        var validationError = ValidateCategoryName(NewCategoryName);
        if (validationError is not null)
        {
            NewCategoryError = validationError;
            return;
        }

        IsOperating = true;
        try
        {
            var result = await _createCategoryUseCase.ExecuteAsync(new CreateCategoryInput(NewCategoryName));
            if (!result.IsSuccess)
            {
                NewCategoryError = result.ErrorMessage ?? "カテゴリの追加に失敗しました。";
                return;
            }

            NewCategoryName = string.Empty;
            HasChanges = true;
            StatusMessage = $"カテゴリ「{result.Value?.Name}」を追加しました。";
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "カテゴリの追加に失敗しました。");
            ErrorMessage = "カテゴリの追加中にエラーが発生しました。";
            return;
        }
        finally
        {
            IsOperating = false;
        }

        await LoadCategoriesAsync();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private void BeginEdit(CategoryItemViewModel? item)
    {
        if (item is null || item.IsSystem)
        {
            return;
        }

        CancelEdit();
        _editingCategoryId = item.Id;
        EditingCategoryName = item.Name;
        EditCategoryError = null;
        item.IsEditing = true;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        foreach (var category in Categories)
        {
            category.IsEditing = false;
        }

        _editingCategoryId = null;
        EditingCategoryName = string.Empty;
        EditCategoryError = null;
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private async Task SaveEditAsync()
    {
        if (_editingCategoryId is null)
        {
            return;
        }

        EditCategoryError = null;
        ErrorMessage = null;
        StatusMessage = null;

        var validationError = ValidateCategoryName(EditingCategoryName);
        if (validationError is not null)
        {
            EditCategoryError = validationError;
            return;
        }

        IsOperating = true;
        try
        {
            var result = await _updateCategoryUseCase.ExecuteAsync(
                new UpdateCategoryInput(_editingCategoryId.Value, EditingCategoryName));

            if (!result.IsSuccess)
            {
                EditCategoryError = result.ErrorMessage ?? "カテゴリ名の変更に失敗しました。";
                return;
            }

            HasChanges = true;
            StatusMessage = $"カテゴリ名を「{result.Value?.Name}」に変更しました。";
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "カテゴリ名の変更に失敗しました。CategoryId: {CategoryId}", _editingCategoryId);
            ErrorMessage = "カテゴリ名の変更中にエラーが発生しました。";
            return;
        }
        finally
        {
            IsOperating = false;
        }

        await LoadCategoriesAsync();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private async Task DeleteCategoryAsync(CategoryItemViewModel? item)
    {
        if (item is null || item.IsSystem)
        {
            return;
        }

        ErrorMessage = null;
        StatusMessage = null;

        var confirmed = await _dialogService.ShowDeleteConfirmationAsync(
            item.Name,
            "このカテゴリを削除しますか？",
            "このカテゴリを使用している学習セットは「未設定」になります。\n削除したデータは元に戻せません。");

        if (!confirmed)
        {
            return;
        }

        IsOperating = true;
        try
        {
            var result = await _deleteCategoryUseCase.ExecuteAsync(item.Id);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? "カテゴリの削除に失敗しました。";
                return;
            }

            HasChanges = true;
            StatusMessage = $"カテゴリ「{item.Name}」を削除しました。";
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "カテゴリの削除に失敗しました。CategoryId: {CategoryId}", item.Id);
            ErrorMessage = "カテゴリの削除中にエラーが発生しました。";
            return;
        }
        finally
        {
            IsOperating = false;
        }

        await LoadCategoriesAsync();
    }

    private static string? ValidateCategoryName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "カテゴリ名を入力してください。";
        }

        try
        {
            _ = Category.ToNormalizedName(name);
            return null;
        }
        catch (ArgumentException ex)
        {
            return ex.Message;
        }
    }
}

