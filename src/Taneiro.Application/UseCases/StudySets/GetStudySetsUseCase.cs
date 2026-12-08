using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.StudySets;

public sealed class GetStudySetsUseCase
{
    private readonly IStudySetRepository _repository;

    public GetStudySetsUseCase(IStudySetRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<IReadOnlyList<StudySet>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _repository.GetAllAsync(cancellationToken);
    }
}

