using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.Categories;

public sealed class GetCategoryByIdUseCase
{
    private readonly ICategoryRepository _repository;

    public GetCategoryByIdUseCase(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<Category?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _repository.GetByIdAsync(id, cancellationToken);
    }
}

