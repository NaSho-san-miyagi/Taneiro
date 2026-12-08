using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.StudySets;

public sealed record UpdateStudySetInput(Guid Id, string Name, string? Description = null);

public sealed class UpdateStudySetUseCase
{
    private readonly IStudySetRepository _repository;

    public UpdateStudySetUseCase(IStudySetRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<StudySet>> ExecuteAsync(UpdateStudySetInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();

        if (input.Id == Guid.Empty)
        {
            return Result<StudySet>.ValidationError("学習セットIDが不正です。");
        }

        var validationError = StudySetInputValidator.Validate(input.Name, input.Description);
        if (validationError is not null)
        {
            return Result<StudySet>.ValidationError(validationError);
        }

        var updated = await _repository.UpdateAsync(input.Id, input.Name, input.Description, cancellationToken);
        if (updated is null)
        {
            return Result<StudySet>.NotFound("対象の学習セットが見つかりません。");
        }

        return Result<StudySet>.Success(updated);
    }
}

