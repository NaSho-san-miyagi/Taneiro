using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.StudySets;

public sealed class UpdateStudySetCategoryUseCase
{
    private readonly IStudySetRepository _studySetRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateStudySetCategoryUseCase(
        IStudySetRepository studySetRepository,
        ICategoryRepository categoryRepository)
    {
        _studySetRepository = studySetRepository ?? throw new ArgumentNullException(nameof(studySetRepository));
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    }

    public async Task<Result<StudySet>> ExecuteAsync(
        Guid studySetId,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (studySetId == Guid.Empty)
        {
            return Result<StudySet>.ValidationError("学習セットIDが不正です。");
        }

        if (categoryId == Guid.Empty)
        {
            return Result<StudySet>.ValidationError("カテゴリIDが不正です。");
        }

        if (categoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId.Value, cancellationToken);
            if (category is null)
            {
                return Result<StudySet>.NotFound("指定されたカテゴリが見つかりません。");
            }
        }

        var existing = await _studySetRepository.GetByIdAsync(studySetId, cancellationToken);
        if (existing is null)
        {
            return Result<StudySet>.NotFound("対象の学習セットが見つかりません。");
        }

        var updated = await _studySetRepository.UpdateAsync(
            existing.Id,
            existing.Name,
            existing.Description,
            categoryId,
            existing.Settings,
            cancellationToken);

        if (updated is null)
        {
            return Result<StudySet>.NotFound("対象の学習セットが見つかりません。");
        }

        return Result<StudySet>.Success(updated);
    }
}

