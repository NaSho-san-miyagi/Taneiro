using Taneiro.Domain.Entities;

namespace Taneiro.Application.Repositories;

/// <summary>
/// カテゴリの永続化操作を定義するリポジトリインターフェース。
/// </summary>
public interface ICategoryRepository
{
    Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Category?> GetByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default);

    Task<Category?> UpdateAsync(Guid id, string name, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

