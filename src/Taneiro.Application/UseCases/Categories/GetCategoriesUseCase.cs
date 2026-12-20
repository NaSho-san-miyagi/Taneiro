using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.Categories;

public sealed class GetCategoriesUseCase
{
    private readonly ICategoryRepository _repository;

    public GetCategoriesUseCase(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<IReadOnlyList<Category>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _repository.GetAllAsync(cancellationToken);
    }
}

