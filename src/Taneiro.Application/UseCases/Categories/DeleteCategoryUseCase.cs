using Taneiro.Application.Common;
using Taneiro.Application.Repositories;

namespace Taneiro.Application.UseCases.Categories;

public sealed class DeleteCategoryUseCase
{
    private readonly ICategoryRepository _repository;

    public DeleteCategoryUseCase(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<bool>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (id == Guid.Empty)
        {
            return Result<bool>.ValidationError("カテゴリIDが不正です。");
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return Result<bool>.NotFound("対象のカテゴリが見つかりません。");
        }

        try
        {
            existing.EnsureDeletable();
        }
        catch (InvalidOperationException ex)
        {
            return Result<bool>.Conflict(ex.Message);
        }

        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return Result<bool>.NotFound("対象のカテゴリが見つかりません。");
        }

        return Result<bool>.Success(true);
    }
}

