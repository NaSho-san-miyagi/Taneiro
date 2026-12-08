using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.StudySets;

public sealed record CreateStudySetInput(string Name, string? Description = null);

public sealed class CreateStudySetUseCase
{
    private readonly IStudySetRepository _repository;

    public CreateStudySetUseCase(IStudySetRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<StudySet>> ExecuteAsync(CreateStudySetInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();

        var validationError = StudySetInputValidator.Validate(input.Name, input.Description);
        if (validationError is not null)
        {
            return Result<StudySet>.ValidationError(validationError);
        }

        var studySet = new StudySet(input.Name, input.Description);
        var created = await _repository.CreateAsync(studySet, cancellationToken);
        return Result<StudySet>.Success(created);
    }
}

