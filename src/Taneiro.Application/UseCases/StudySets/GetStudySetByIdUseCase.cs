using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.StudySets;

public sealed class GetStudySetByIdUseCase
{
    private readonly IStudySetRepository _repository;

    public GetStudySetByIdUseCase(IStudySetRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<StudySet?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _repository.GetByIdAsync(id, cancellationToken);
    }
}

