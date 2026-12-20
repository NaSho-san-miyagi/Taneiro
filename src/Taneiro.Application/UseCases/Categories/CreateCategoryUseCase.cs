using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.Categories;

public sealed record CreateCategoryInput(string Name, int SortOrder = Category.DefaultUserSortOrder);

public sealed class CreateCategoryUseCase
{
    private readonly ICategoryRepository _repository;

    public CreateCategoryUseCase(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<Category>> ExecuteAsync(CreateCategoryInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();

        string normalizedName;
        try
        {
            normalizedName = Category.ToNormalizedName(input.Name);
        }
        catch (ArgumentException ex)
        {
            return Result<Category>.ValidationError(ex.Message);
        }

        var existing = await _repository.GetByNormalizedNameAsync(normalizedName, cancellationToken);
        if (existing is not null)
        {
            return Result<Category>.Conflict("同じ名前のカテゴリが既に存在します。");
        }

        var category = new Category(input.Name, input.SortOrder);
        var created = await _repository.CreateAsync(category, cancellationToken);
        return Result<Category>.Success(created);
    }
}

