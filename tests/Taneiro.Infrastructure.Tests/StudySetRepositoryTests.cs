using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;
using Taneiro.Infrastructure.Data;
using Taneiro.Infrastructure.Repositories;

namespace Taneiro.Infrastructure.Tests;

public sealed class StudySetRepositoryTests : IAsyncLifetime
{
    private readonly string _tempDirectory;
    private readonly string _databasePath;
    private readonly ServiceProvider _serviceProvider;

    public StudySetRepositoryTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "TaneiroTests", Guid.NewGuid().ToString("N"));
        _databasePath = Path.Combine(_tempDirectory, "taneiro.repo.test.db");

        var services = new ServiceCollection();
        var options = new DatabaseOptions { DatabasePath = _databasePath };
        services.AddSingleton(options);
        services.AddDbContextFactory<TaneiroDbContext>(builder =>
            builder.UseSqlite(options.ConnectionString));
        services.AddTransient<DatabaseInitializer>();
        services.AddSingleton<IStudySetRepository, StudySetRepository>();

        _serviceProvider = services.BuildServiceProvider();
    }

    public async Task InitializeAsync()
    {
        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();
    }

    public Task DisposeAsync()
    {
        _serviceProvider.Dispose();
        SqliteConnection.ClearAllPools();

        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }

        return Task.CompletedTask;
    }

    [Fact]
    public async Task CreateAsync_PersistsAndReturnsStudySet()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        var studySet = new StudySet("SQLite 学習", "基礎文法");

        var created = await repository.CreateAsync(studySet);

        Assert.Equal(studySet.Id, created.Id);
        Assert.Equal("SQLite 学習", created.Name);

        var loaded = await repository.GetByIdAsync(studySet.Id);
        Assert.NotNull(loaded);
        Assert.Equal("SQLite 学習", loaded.Name);
        Assert.Equal("基礎文法", loaded.Description);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsNewestFirst()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();

        var first = new StudySet("古いセット");
        await repository.CreateAsync(first);
        await Task.Delay(20);

        var second = new StudySet("新しいセット");
        await repository.CreateAsync(second);

        var all = await repository.GetAllAsync();

        Assert.Equal(2, all.Count);
        Assert.Equal(second.Id, all[0].Id);
        Assert.Equal(first.Id, all[1].Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenNotFound()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();

        var loaded = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(loaded);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesExistingStudySet()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        var studySet = await repository.CreateAsync(new StudySet("変更前", "旧説明"));

        var updated = await repository.UpdateAsync(studySet.Id, "変更後", "新説明");

        Assert.NotNull(updated);
        Assert.Equal("変更後", updated.Name);
        Assert.Equal("新説明", updated.Description);

        var reloaded = await repository.GetByIdAsync(studySet.Id);
        Assert.NotNull(reloaded);
        Assert.Equal("変更後", reloaded.Name);
        Assert.Equal("新説明", reloaded.Description);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenNotFound()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();

        var updated = await repository.UpdateAsync(Guid.NewGuid(), "存在しない", null);

        Assert.Null(updated);
    }

    [Fact]
    public async Task DeleteAsync_RemovesExistingStudySet()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        var studySet = await repository.CreateAsync(new StudySet("削除予定"));

        var deleted = await repository.DeleteAsync(studySet.Id);

        Assert.True(deleted);
        Assert.Null(await repository.GetByIdAsync(studySet.Id));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenNotFound()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();

        var deleted = await repository.DeleteAsync(Guid.NewGuid());

        Assert.False(deleted);
    }

    [Fact]
    public async Task CreatedData_PersistsAcrossNewServiceProviderInstances()
    {
        var studySet = new StudySet("永続化テスト", "再接続確認");

        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        await repository.CreateAsync(studySet);

        var services = new ServiceCollection();
        var options = new DatabaseOptions { DatabasePath = _databasePath };
        services.AddSingleton(options);
        services.AddDbContextFactory<TaneiroDbContext>(builder =>
            builder.UseSqlite(options.ConnectionString));
        services.AddSingleton<IStudySetRepository, StudySetRepository>();

        await using var newProvider = services.BuildServiceProvider();
        var newRepository = newProvider.GetRequiredService<IStudySetRepository>();
        var loaded = await newRepository.GetByIdAsync(studySet.Id);

        Assert.NotNull(loaded);
        Assert.Equal(studySet.Id, loaded.Id);
        Assert.Equal("永続化テスト", loaded.Name);
        Assert.Equal("再接続確認", loaded.Description);
    }

    [Fact]
    public async Task CreateAndLoad_PreservesCategoryAndStudySettings()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        var englishCategoryId = SystemCategoryDefinitions.All.First(x => x.Name == "英語").Id;
        var settings = new StudySettings(25, QuestionOrder.Random, 600);

        var studySet = new StudySet("TOEIC 単語", "頻出", englishCategoryId, settings);
        await repository.CreateAsync(studySet);

        var loaded = await repository.GetByIdAsync(studySet.Id);

        Assert.NotNull(loaded);
        Assert.Equal(englishCategoryId, loaded.CategoryId);
        Assert.NotNull(loaded.Category);
        Assert.Equal("英語", loaded.Category.Name);
        Assert.Equal(settings, loaded.Settings);
    }

    [Fact]
    public async Task LegacyUpdateAsync_PreservesCategoryAndSettings()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        var mathCategoryId = SystemCategoryDefinitions.All.First(x => x.Name == "数学").Id;
        var settings = new StudySettings(15, QuestionOrder.Random, 300);

        var created = await repository.CreateAsync(new StudySet("数学I", "旧説明", mathCategoryId, settings));

        var updated = await repository.UpdateAsync(created.Id, "数学IA", "新説明");

        Assert.NotNull(updated);
        Assert.Equal("数学IA", updated.Name);
        Assert.Equal("新説明", updated.Description);
        Assert.Equal(mathCategoryId, updated.CategoryId);
        Assert.Equal(settings, updated.Settings);
    }

    [Fact]
    public async Task ExtendedUpdateAsync_UpdatesCategoryAndSettings()
    {
        var repository = _serviceProvider.GetRequiredService<IStudySetRepository>();
        var created = await repository.CreateAsync(new StudySet("初期セット"));
        var scienceCategoryId = SystemCategoryDefinitions.All.First(x => x.Name == "理科").Id;
        var newSettings = new StudySettings(40, QuestionOrder.Random, 900);

        var updated = await repository.UpdateAsync(
            created.Id,
            "物理基礎",
            "力学",
            scienceCategoryId,
            newSettings);

        Assert.NotNull(updated);
        Assert.Equal("物理基礎", updated.Name);
        Assert.Equal(scienceCategoryId, updated.CategoryId);
        Assert.Equal("理科", updated.Category?.Name);
        Assert.Equal(newSettings, updated.Settings);
    }
}

