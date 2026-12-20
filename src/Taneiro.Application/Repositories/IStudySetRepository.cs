using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.Application.Repositories;

/// <summary>
/// 学習セットの永続化操作を定義するリポジトリインターフェース。
/// </summary>
public interface IStudySetRepository
{
    Task<StudySet> CreateAsync(StudySet studySet, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StudySet>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<StudySet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<StudySet?> UpdateAsync(Guid id, string name, string? description, CancellationToken cancellationToken = default);

    Task<StudySet?> UpdateAsync(
        Guid id,
        string name,
        string? description,
        Guid? categoryId,
        StudySettings settings,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

