using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Application.UseCases.StudySets;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.Application.Tests;

public sealed class StudySetSettingsAndCategoryUseCasesTests
{
    private readonly InMemoryStudySetRepository _studySetRepository = new();
    private readonly CategoryUseCasesTests.FakeCategoryRepository _categoryRepository = new();

    [Fact]
    public async Task UpdateStudySetSettings_SucceedsWithValidSettings()
    {
        var studySet = new StudySet("英単語");
        _studySetRepository.Seed(studySet);
        var useCase = new UpdateStudySetSettingsUseCase(_studySetRepository);

        var result = await useCase.ExecuteAsync(
            new UpdateStudySetSettingsInput(studySet.Id, 25, QuestionOrder.Random, 300));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(25, result.Value.Settings.DefaultQuestionCount);
        Assert.Equal(QuestionOrder.Random, result.Value.Settings.QuestionOrder);
        Assert.Equal(300, result.Value.Settings.TimeLimitSeconds);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(101, null)]
    [InlineData(10, 0)]
    [InlineData(10, 3601)]
    public async Task UpdateStudySetSettings_RejectsInvalidSettings(int questionCount, int? timeLimitSeconds)
    {
        var studySet = new StudySet("英単語");
        _studySetRepository.Seed(studySet);
        var useCase = new UpdateStudySetSettingsUseCase(_studySetRepository);

        var result = await useCase.ExecuteAsync(
            new UpdateStudySetSettingsInput(studySet.Id, questionCount, QuestionOrder.Sequential, timeLimitSeconds));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Validation, result.ErrorKind);
    }

    [Fact]
    public async Task UpdateStudySetSettings_ReturnsNotFoundWhenStudySetMissing()
    {
        var useCase = new UpdateStudySetSettingsUseCase(_studySetRepository);

        var result = await useCase.ExecuteAsync(
            new UpdateStudySetSettingsInput(Guid.NewGuid(), 10, QuestionOrder.Sequential, null));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.NotFound, result.ErrorKind);
    }

    [Fact]
    public async Task UpdateStudySetCategory_SetsAndClearsCategory()
    {
        var category = new Category("英語");
        var studySet = new StudySet("TOEIC");
        _categoryRepository.Seed(category);
        _studySetRepository.Seed(studySet);

        var useCase = new UpdateStudySetCategoryUseCase(_studySetRepository, _categoryRepository);

        var setResult = await useCase.ExecuteAsync(studySet.Id, category.Id);
        Assert.True(setResult.IsSuccess);
        Assert.Equal(category.Id, setResult.Value?.CategoryId);

        var clearResult = await useCase.ExecuteAsync(studySet.Id, null);
        Assert.True(clearResult.IsSuccess);
        Assert.Null(clearResult.Value?.CategoryId);
    }

    [Fact]
    public async Task UpdateStudySetCategory_ReturnsNotFoundWhenStudySetOrCategoryMissing()
    {
        var category = new Category("英語");
        var studySet = new StudySet("TOEIC");
        _categoryRepository.Seed(category);
        _studySetRepository.Seed(studySet);

        var useCase = new UpdateStudySetCategoryUseCase(_studySetRepository, _categoryRepository);

        var missingCategoryResult = await useCase.ExecuteAsync(studySet.Id, Guid.NewGuid());
        Assert.False(missingCategoryResult.IsSuccess);
        Assert.Equal(OperationErrorKind.NotFound, missingCategoryResult.ErrorKind);

        var missingStudySetResult = await useCase.ExecuteAsync(Guid.NewGuid(), category.Id);
        Assert.False(missingStudySetResult.IsSuccess);
        Assert.Equal(OperationErrorKind.NotFound, missingStudySetResult.ErrorKind);
    }

    private sealed class InMemoryStudySetRepository : IStudySetRepository
    {
        public List<StudySet> Items { get; } = [];

        public void Seed(StudySet studySet) => Items.Add(studySet);

        public Task<StudySet> CreateAsync(StudySet studySet, CancellationToken cancellationToken = default)
        {
            Items.Add(studySet);
            return Task.FromResult(studySet);
        }

        public Task<IReadOnlyList<StudySet>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<StudySet>>(Items);

        public Task<StudySet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

        public Task<StudySet?> UpdateAsync(Guid id, string name, string? description, CancellationToken cancellationToken = default)
        {
            var existing = Items.FirstOrDefault(x => x.Id == id);
            existing?.Update(name, description);
            return Task.FromResult(existing);
        }

        public Task<StudySet?> UpdateAsync(
            Guid id,
            string name,
            string? description,
            Guid? categoryId,
            StudySettings settings,
            CancellationToken cancellationToken = default)
        {
            var existing = Items.FirstOrDefault(x => x.Id == id);
            existing?.Update(name, description, categoryId, settings);
            return Task.FromResult(existing);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var existing = Items.FirstOrDefault(x => x.Id == id);
            if (existing is null)
            {
                return Task.FromResult(false);
            }

            Items.Remove(existing);
            return Task.FromResult(true);
        }
    }
}

