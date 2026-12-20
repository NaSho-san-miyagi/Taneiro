using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.Application.UseCases.StudySets;

public sealed record UpdateStudySetSettingsInput(
    Guid StudySetId,
    int DefaultQuestionCount,
    QuestionOrder QuestionOrder,
    int? TimeLimitSeconds);

public sealed class UpdateStudySetSettingsUseCase
{
    private readonly IStudySetRepository _studySetRepository;

    public UpdateStudySetSettingsUseCase(IStudySetRepository studySetRepository)
    {
        _studySetRepository = studySetRepository ?? throw new ArgumentNullException(nameof(studySetRepository));
    }

    public async Task<Result<StudySet>> ExecuteAsync(
        UpdateStudySetSettingsInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();

        if (input.StudySetId == Guid.Empty)
        {
            return Result<StudySet>.ValidationError("学習セットIDが不正です。");
        }

        StudySettings settings;
        try
        {
            settings = new StudySettings(
                input.DefaultQuestionCount,
                input.QuestionOrder,
                input.TimeLimitSeconds);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Result<StudySet>.ValidationError(ex.Message);
        }

        var existing = await _studySetRepository.GetByIdAsync(input.StudySetId, cancellationToken);
        if (existing is null)
        {
            return Result<StudySet>.NotFound("対象の学習セットが見つかりません。");
        }

        var updated = await _studySetRepository.UpdateAsync(
            existing.Id,
            existing.Name,
            existing.Description,
            existing.CategoryId,
            settings,
            cancellationToken);

        if (updated is null)
        {
            return Result<StudySet>.NotFound("対象の学習セットが見つかりません。");
        }

        return Result<StudySet>.Success(updated);
    }
}

