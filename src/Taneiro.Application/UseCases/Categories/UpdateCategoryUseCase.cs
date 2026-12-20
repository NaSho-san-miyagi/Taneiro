using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.Categories;

public sealed record UpdateCategoryInput(Guid Id, string Name);

public sealed class UpdateCategoryUseCase
{
    private readonly ICategoryRepository _repository;

    public UpdateCategoryUseCase(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<Category>> ExecuteAsync(UpdateCategoryInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();

        if (input.Id == Guid.Empty)
        {
            return Result<Category>.ValidationError("カテゴリIDが不正です。");
        }

        string normalizedName;
        try
        {
            normalizedName = Category.ToNormalizedName(input.Name);
        }
        catch (ArgumentException ex)
        {
            return Result<Category>.ValidationError(ex.Message);
        }

        var existing = await _repository.GetByIdAsync(input.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Category>.NotFound("対象のカテゴリが見つかりません。");
        }

        if (existing.IsSystem)
        {
            return Result<Category>.Conflict("標準カテゴリの名前は変更できません。");
        }

        var duplicate = await _repository.GetByNormalizedNameAsync(normalizedName, cancellationToken);
        if (duplicate is not null && duplicate.Id != input.Id)
        {
            return Result<Category>.Conflict("同じ名前のカテゴリが既に存在します。");
        }

        var updated = await _repository.UpdateAsync(input.Id, input.Name, cancellationToken);
        if (updated is null)
        {
            return Result<Category>.NotFound("対象のカテゴリが見つかりません。");
        }

        return Result<Category>.Success(updated);
    }
}

