using Taneiro.Application.Common;
using Taneiro.Application.Repositories;

namespace Taneiro.Application.UseCases.StudySets;

public sealed class DeleteStudySetUseCase
{
    private readonly IStudySetRepository _repository;

    public DeleteStudySetUseCase(IStudySetRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<bool>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (id == Guid.Empty)
        {
            return Result<bool>.ValidationError("学習セットIDが不正です。");
        }

        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return Result<bool>.NotFound("対象の学習セットが見つかりません。");
        }

        return Result<bool>.Success(true);
    }
}

