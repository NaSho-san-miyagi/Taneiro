using Microsoft.Extensions.Logging.Abstractions;
using Taneiro.App.Services;
using Taneiro.App.ViewModels.Dialogs;
using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Application.UseCases.Categories;
using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.App.Tests;

public sealed class CategoryManagerViewModelTests
{
    private readonly InMemoryCategoryRepository _repository = new();
    private readonly FakeDialogService _dialogService = new();

    private CategoryManagerViewModel CreateViewModel() =>
        new(
            new GetCategoriesUseCase(_repository),
            new CreateCategoryUseCase(_repository),
            new UpdateCategoryUseCase(_repository),
            new DeleteCategoryUseCase(_repository),
            _dialogService,
            NullLogger<CategoryManagerViewModel>.Instance);

    [Fact]
    public async Task LoadCategories_DistinguishesSystemAndUserCategories()
    {
        _repository.Seed(Category.CreateSystem(Guid.NewGuid(), "国語", 1));
        _repository.Seed(new Category("独自", 100));
        var vm = CreateViewModel();

        await vm.LoadCategoriesAsync();

        Assert.Equal(2, vm.Categories.Count);
        Assert.True(vm.Categories[0].IsSystem);
        Assert.False(vm.Categories[0].CanModify);
        Assert.False(vm.Categories[1].IsSystem);
        Assert.True(vm.Categories[1].CanModify);
    }

    [Fact]
    public async Task AddCategory_CreatesUserCategoryAndRejectsDuplicate()
    {
        var vm = CreateViewModel();
        await vm.LoadCategoriesAsync();

        vm.NewCategoryName = "プログラミング";
        await vm.AddCategoryCommand.ExecuteAsync(null);

        Assert.True(vm.HasChanges);
        Assert.Single(vm.Categories);

        vm.NewCategoryName = "ﾌﾟﾛｸﾞﾗﾐﾝｸﾞ";
        await vm.AddCategoryCommand.ExecuteAsync(null);

        Assert.True(vm.HasNewCategoryError);
        Assert.Single(vm.Categories);
    }

    [Fact]
    public async Task EditAndDelete_WorkForUserCategoryAndIgnoreSystemCategory()
    {
        var systemCategory = Category.CreateSystem(Guid.NewGuid(), "数学", 2);
        var userCategory = new Category("削除候補");
        _repository.Seed(systemCategory);
        _repository.Seed(userCategory);
        var vm = CreateViewModel();
        await vm.LoadCategoriesAsync();

        // 標準カテゴリは編集開始・削除されない
        vm.BeginEditCommand.Execute(vm.Categories[0]);
        Assert.False(vm.Categories[0].IsEditing);

        await vm.DeleteCategoryCommand.ExecuteAsync(vm.Categories[0]);
        Assert.Equal(2, vm.Categories.Count);

        // 独自カテゴリは名前変更・削除できる
        vm.BeginEditCommand.Execute(vm.Categories[1]);
        Assert.True(vm.Categories[1].IsEditing);
        vm.EditingCategoryName = "変更後カテゴリ";
        await vm.SaveEditCommand.ExecuteAsync(null);

        Assert.Contains(vm.Categories, c => c.Name == "変更後カテゴリ");

        var targetItem = vm.Categories.Single(c => c.Name == "変更後カテゴリ");
        await vm.DeleteCategoryCommand.ExecuteAsync(targetItem);

        Assert.Single(vm.Categories);
        Assert.Equal("数学", vm.Categories[0].Name);
    }

    private sealed class FakeDialogService : IDialogService
    {
        public Task<bool> ShowCreateStudySetDialogAsync(
            IReadOnlyList<Category> categories,
            Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync) =>
            Task.FromResult(false);

        public Task<bool> ShowEditStudySetDialogAsync(
            string initialName,
            string? initialDescription,
            Guid? initialCategoryId,
            StudySettings initialSettings,
            IReadOnlyList<Category> categories,
            Func<StudySetEditorSaveRequest, Task<Result<StudySet>>> onSaveAsync) =>
            Task.FromResult(false);

        public Task<bool> ShowDeleteConfirmationAsync(
            string targetName,
            string titleMessage = "",
            string detailMessage = "") =>
            Task.FromResult(true);

        public Task<bool> ShowCategoryManagerDialogAsync() =>
            Task.FromResult(false);
    }

    private sealed class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _items = [];

        public void Seed(Category category) => _items.Add(category);

        public Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default)
        {
            _items.Add(category);
            return Task.FromResult(category);
        }

        public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Category> ordered = _items
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name, StringComparer.Ordinal)
                .ThenBy(x => x.Id)
                .ToList();
            return Task.FromResult(ordered);
        }

        public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(x => x.Id == id));

        public Task<Category?> GetByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(x => x.NormalizedName == normalizedName));

        public Task<Category?> UpdateAsync(Guid id, string name, CancellationToken cancellationToken = default)
        {
            var existing = _items.FirstOrDefault(x => x.Id == id);
            existing?.Rename(name);
            return Task.FromResult(existing);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var existing = _items.FirstOrDefault(x => x.Id == id);
            if (existing is null)
            {
                return Task.FromResult(false);
            }

            _items.Remove(existing);
            return Task.FromResult(true);
        }
    }
}

