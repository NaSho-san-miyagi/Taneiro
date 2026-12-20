using Taneiro.Application.Common;
using Taneiro.Application.Repositories;
using Taneiro.Application.UseCases.StudySets;
using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.Application.Tests;

public sealed class StudySetUseCasesTests
{
    private readonly FakeStudySetRepository _repository = new();

    [Fact]
    public async Task CreateStudySet_SucceedsWithValidInput()
    {
        var useCase = new CreateStudySetUseCase(_repository);

        var result = await useCase.ExecuteAsync(new CreateStudySetInput("応用情報技術者", "午後対策"));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("応用情報技術者", result.Value.Name);
        Assert.Equal("午後対策", result.Value.Description);
        Assert.Single(_repository.Items);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateStudySet_RejectsBlankName(string invalidName)
    {
        var useCase = new CreateStudySetUseCase(_repository);

        var result = await useCase.ExecuteAsync(new CreateStudySetInput(invalidName, "説明"));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Validation, result.ErrorKind);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task CreateStudySet_RejectsNameExceedingMaxLength()
    {
        var useCase = new CreateStudySetUseCase(_repository);
        var tooLongName = new string('あ', StudySet.NameMaxLength + 1);

        var result = await useCase.ExecuteAsync(new CreateStudySetInput(tooLongName));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Validation, result.ErrorKind);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task CreateStudySet_RejectsDescriptionExceedingMaxLength()
    {
        var useCase = new CreateStudySetUseCase(_repository);
        var tooLongDescription = new string('あ', StudySet.DescriptionMaxLength + 1);

        var result = await useCase.ExecuteAsync(new CreateStudySetInput("有効な名前", tooLongDescription));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.Validation, result.ErrorKind);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task GetStudySets_ReturnsAllStudySets()
    {
        _repository.Seed(new StudySet("セット1"));
        _repository.Seed(new StudySet("セット2"));
        var useCase = new GetStudySetsUseCase(_repository);

        var results = await useCase.ExecuteAsync();

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public async Task GetStudySetById_ReturnsStudySetWhenExists()
    {
        var studySet = new StudySet("英単語");
        _repository.Seed(studySet);
        var useCase = new GetStudySetByIdUseCase(_repository);

        var loaded = await useCase.ExecuteAsync(studySet.Id);

        Assert.NotNull(loaded);
        Assert.Equal(studySet.Id, loaded.Id);
        Assert.Equal("英単語", loaded.Name);
    }

    [Fact]
    public async Task GetStudySetById_ReturnsNullWhenNotFound()
    {
        var useCase = new GetStudySetByIdUseCase(_repository);

        var loaded = await useCase.ExecuteAsync(Guid.NewGuid());

        Assert.Null(loaded);
    }

    [Fact]
    public async Task UpdateStudySet_SucceedsWhenExists()
    {
        var studySet = new StudySet("更新前", "旧説明");
        _repository.Seed(studySet);
        var useCase = new UpdateStudySetUseCase(_repository);

        var result = await useCase.ExecuteAsync(new UpdateStudySetInput(studySet.Id, "更新後", "新説明"));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("更新後", result.Value.Name);
        Assert.Equal("新説明", result.Value.Description);
    }

    [Fact]
    public async Task UpdateStudySet_ReturnsNotFoundWhenTargetDoesNotExist()
    {
        var useCase = new UpdateStudySetUseCase(_repository);

        var result = await useCase.ExecuteAsync(new UpdateStudySetInput(Guid.NewGuid(), "更新後", null));

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.NotFound, result.ErrorKind);
    }

    [Fact]
    public async Task DeleteStudySet_SucceedsWhenExists()
    {
        var studySet = new StudySet("削除対象");
        _repository.Seed(studySet);
        var useCase = new DeleteStudySetUseCase(_repository);

        var result = await useCase.ExecuteAsync(studySet.Id);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task DeleteStudySet_ReturnsNotFoundWhenTargetDoesNotExist()
    {
        var useCase = new DeleteStudySetUseCase(_repository);

        var result = await useCase.ExecuteAsync(Guid.NewGuid());

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorKind.NotFound, result.ErrorKind);
    }

    private sealed class FakeStudySetRepository : IStudySetRepository
    {
        public List<StudySet> Items { get; } = [];

        public void Seed(StudySet studySet) => Items.Add(studySet);

        public Task<StudySet> CreateAsync(StudySet studySet, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Items.Add(studySet);
            return Task.FromResult(studySet);
        }

        public Task<IReadOnlyList<StudySet>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IReadOnlyList<StudySet> ordered = Items
                .OrderByDescending(x => x.CreatedAtUtc)
                .ThenByDescending(x => x.Id)
                .ToList();
            return Task.FromResult(ordered);
        }

        public Task<StudySet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
        }

        public Task<StudySet?> UpdateAsync(
            Guid id,
            string name,
            string? description,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = Items.FirstOrDefault(x => x.Id == id);
            if (existing is null)
            {
                return Task.FromResult<StudySet?>(null);
            }

            existing.Update(name, description);
            return Task.FromResult<StudySet?>(existing);
        }

        public Task<StudySet?> UpdateAsync(
            Guid id,
            string name,
            string? description,
            Guid? categoryId,
            StudySettings settings,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = Items.FirstOrDefault(x => x.Id == id);
            if (existing is null)
            {
                return Task.FromResult<StudySet?>(null);
            }

            existing.Update(name, description, categoryId, settings);
            return Task.FromResult<StudySet?>(existing);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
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

