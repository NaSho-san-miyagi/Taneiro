using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;
using Taneiro.Infrastructure.Data;
using Taneiro.Infrastructure.Repositories;

namespace Taneiro.Infrastructure.Tests;

public sealed class CategoryRepositoryTests : IAsyncLifetime
{
    private readonly string _tempDirectory;
    private readonly string _databasePath;
    private readonly ServiceProvider _serviceProvider;

    public CategoryRepositoryTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "TaneiroTests", Guid.NewGuid().ToString("N"));
        _databasePath = Path.Combine(_tempDirectory, "taneiro.category.test.db");

        var services = new ServiceCollection();
        var options = new DatabaseOptions { DatabasePath = _databasePath };
        services.AddSingleton(options);
        services.AddDbContextFactory<TaneiroDbContext>(builder =>
            builder.UseSqlite(options.ConnectionString));
        services.AddTransient<DatabaseInitializer>();
        services.AddSingleton<ICategoryRepository, CategoryRepository>();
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
    public async Task CreateGetAndList_WorkForUserCategory()
    {
        var repository = _serviceProvider.GetRequiredService<ICategoryRepository>();
        var category = new Category("独自プログラミング");

        var created = await repository.CreateAsync(category);
        var byId = await repository.GetByIdAsync(created.Id);
        var byNormalized = await repository.GetByNormalizedNameAsync(Category.ToNormalizedName("独自ﾌﾟﾛｸﾞﾗﾐﾝｸﾞ"));
        var all = await repository.GetAllAsync();

        Assert.NotNull(byId);
        Assert.Equal("独自プログラミング", byId.Name);
        Assert.NotNull(byNormalized);
        Assert.Equal(created.Id, byNormalized.Id);
        Assert.Equal(12, all.Count);
        Assert.Equal(created.Id, all[^1].Id);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateNormalizedNameAtDatabaseLevel()
    {
        var repository = _serviceProvider.GetRequiredService<ICategoryRepository>();
        await repository.CreateAsync(new Category("IT資格"));

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            repository.CreateAsync(new Category("ｉｔ資格")));
    }

    [Fact]
    public async Task UpdateAndDelete_WorkForUserCategory()
    {
        var repository = _serviceProvider.GetRequiredService<ICategoryRepository>();
        var category = await repository.CreateAsync(new Category("変更前"));

        var updated = await repository.UpdateAsync(category.Id, "変更後");
        Assert.NotNull(updated);
        Assert.Equal("変更後", updated.Name);

        var deleted = await repository.DeleteAsync(category.Id);
        Assert.True(deleted);
        Assert.Null(await repository.GetByIdAsync(category.Id));
    }

    [Fact]
    public async Task DeleteAsync_SetsStudySetCategoryIdToNullWithoutDeletingStudySet()
    {
        var categoryRepository = _serviceProvider.GetRequiredService<ICategoryRepository>();
        var studySetRepository = _serviceProvider.GetRequiredService<IStudySetRepository>();

        var category = await categoryRepository.CreateAsync(new Category("一時カテゴリ"));
        var studySet = await studySetRepository.CreateAsync(
            new StudySet("重要セット", "削除されてはいけない", category.Id));

        var deleted = await categoryRepository.DeleteAsync(category.Id);

        Assert.True(deleted);

        var loadedStudySet = await studySetRepository.GetByIdAsync(studySet.Id);
        Assert.NotNull(loadedStudySet);
        Assert.Null(loadedStudySet.CategoryId);
        Assert.Null(loadedStudySet.Category);
    }
}

