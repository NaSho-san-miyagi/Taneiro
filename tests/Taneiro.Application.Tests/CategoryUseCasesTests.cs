using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Application.UseCases.Categories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.Tests;

public sealed class CategoryUseCasesTests
{
    private readonly FakeCategoryRepository _repository = new();

    [Fact]
    public async Task CreateCategory_SucceedsWithValidName()
    {
        var useCase = new CreateCategoryUseCase(_repository);

        var result = await useCase.ExecuteAsync(new CreateCategoryInput("  独自資格  "));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("独自資格", result.Value.Name);
        Assert.False(result.Value.IsSystem);
        Assert.Single(_repository.Items);
    }

    [Theory]
    [InlineData("IT資格", "ｉｔ資格")]
    [InlineData("カタカナ", "  ｶﾀｶﾅ  ")]
    public async Task CreateCategory_RejectsDuplicateNormalizedName(string existingName, string duplicateName)
    {
        _repository.Seed(new Category(existingName));
        var useCase = new CreateCategoryUseCase(_repository);

        var result = await useCase.ExecuteAsync(new CreateCategoryInput(duplicateName));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Conflict, result.ErrorKind);
        Assert.Single(_repository.Items);
    }

    [Fact]
    public async Task GetCategories_ReturnsAllOrderedCategories()
    {
        _repository.Seed(Category.CreateSystem(Guid.NewGuid(), "英語", 3));
        _repository.Seed(Category.CreateSystem(Guid.NewGuid(), "国語", 1));
        _repository.Seed(new Category("独自", 100));
        var useCase = new GetCategoriesUseCase(_repository);

        var list = await useCase.ExecuteAsync();

        Assert.Equal(3, list.Count);
        Assert.Equal("国語", list[0].Name);
        Assert.Equal("英語", list[1].Name);
        Assert.Equal("独自", list[2].Name);
    }

    [Fact]
    public async Task GetCategoryById_ReturnsCategoryWhenExistsAndNullWhenMissing()
    {
        var category = new Category("TOEIC");
        _repository.Seed(category);
        var useCase = new GetCategoryByIdUseCase(_repository);

        var found = await useCase.ExecuteAsync(category.Id);
        var missing = await useCase.ExecuteAsync(Guid.NewGuid());

        Assert.NotNull(found);
        Assert.Equal(category.Id, found.Id);
        Assert.Null(missing);
    }

    [Fact]
    public async Task UpdateCategory_RejectsSystemCategory()
    {
        var systemCategory = Category.CreateSystem(Guid.NewGuid(), "数学", 2);
        _repository.Seed(systemCategory);
        var useCase = new UpdateCategoryUseCase(_repository);

        var result = await useCase.ExecuteAsync(new UpdateCategoryInput(systemCategory.Id, "新数学"));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Conflict, result.ErrorKind);
        Assert.Equal("数学", systemCategory.Name);
    }

    [Fact]
    public async Task DeleteCategory_RejectsSystemCategory()
    {
        var systemCategory = Category.CreateSystem(Guid.NewGuid(), "理科", 4);
        _repository.Seed(systemCategory);
        var useCase = new DeleteCategoryUseCase(_repository);

        var result = await useCase.ExecuteAsync(systemCategory.Id);

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Conflict, result.ErrorKind);
        Assert.Single(_repository.Items);
    }

    [Fact]
    public async Task UpdateCategory_SucceedsForUserCategoryAndRejectsDuplicate()
    {
        var first = new Category("簿記");
        var second = new Category("FP");
        _repository.Seed(first);
        _repository.Seed(second);
        var useCase = new UpdateCategoryUseCase(_repository);

        var duplicateResult = await useCase.ExecuteAsync(new UpdateCategoryInput(second.Id, "簿記"));
        Assert.False(duplicateResult.IsSuccess);
        Assert.Equal(OperationErrorKind.Conflict, duplicateResult.ErrorKind);

        var successResult = await useCase.ExecuteAsync(new UpdateCategoryInput(second.Id, "FP2級"));
        Assert.True(successResult.IsSuccess);
        Assert.Equal("FP2級", successResult.Value?.Name);
    }

    [Fact]
    public async Task DeleteCategory_SucceedsForUserCategoryAndReturnsNotFoundWhenMissing()
    {
        var userCategory = new Category("一時カテゴリ");
        _repository.Seed(userCategory);
        var useCase = new DeleteCategoryUseCase(_repository);

        var deletedResult = await useCase.ExecuteAsync(userCategory.Id);
        var notFoundResult = await useCase.ExecuteAsync(Guid.NewGuid());

        Assert.True(deletedResult.IsSuccess);
        Assert.Empty(_repository.Items);
        Assert.False(notFoundResult.IsSuccess);
        Assert.Equal(OperationErrorKind.NotFound, notFoundResult.ErrorKind);
    }

    internal sealed class FakeCategoryRepository : ICategoryRepository
    {
        public List<Category> Items { get; } = [];

        public void Seed(Category category) => Items.Add(category);

        public Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Items.Add(category);
            return Task.FromResult(category);
        }

        public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IReadOnlyList<Category> ordered = Items
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name, StringComparer.Ordinal)
                .ThenBy(x => x.Id)
                .ToList();
            return Task.FromResult(ordered);
        }

        public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
        }

        public Task<Category?> GetByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Items.FirstOrDefault(x => x.NormalizedName == normalizedName));
        }

        public Task<Category?> UpdateAsync(Guid id, string name, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = Items.FirstOrDefault(x => x.Id == id);
            if (existing is null)
            {
                return Task.FromResult<Category?>(null);
            }

            existing.Rename(name);
            return Task.FromResult<Category?>(existing);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = Items.FirstOrDefault(x => x.Id == id);
            if (existing is null)
            {
                return Task.FromResult(false);
            }

            Items.Remove(existing);
            return Task.FromResult(true);
        }
    }
}

