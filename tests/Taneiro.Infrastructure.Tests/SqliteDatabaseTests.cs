using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Infrastructure.Data;

namespace Taneiro.Infrastructure.Tests;

public sealed class SqliteDatabaseTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _databasePath;
    private readonly ServiceProvider _serviceProvider;

    public SqliteDatabaseTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "TaneiroTests", Guid.NewGuid().ToString("N"));
        _databasePath = Path.Combine(_tempDirectory, "taneiro.test.db");

        var services = new ServiceCollection();
        var options = new DatabaseOptions { DatabasePath = _databasePath };
        services.AddSingleton(options);
        services.AddDbContext<TaneiroDbContext>(builder =>
            builder.UseSqlite(options.ConnectionString));
        services.AddTransient<DatabaseInitializer>();

        _serviceProvider = services.BuildServiceProvider();
    }

    [Fact]
    public async Task InitializeAsync_CreatesDatabaseFileAndAppliesMigration()
    {
        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();

        await initializer.InitializeAsync();

        Assert.True(File.Exists(_databasePath));

        await using var scope = _serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TaneiroDbContext>();

        Assert.True(await dbContext.Database.CanConnectAsync());

        var appliedMigrations = (await dbContext.Database.GetAppliedMigrationsAsync()).ToList();
        var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

        Assert.Contains("20261208000000_InitialCreate", appliedMigrations);
        Assert.Contains("20261220000000_AddCategoryAndStudySettings", appliedMigrations);
        Assert.Empty(pendingMigrations);
    }

    [Fact]
    public async Task InitializeAsync_CreatesStudySetsTable()
    {
        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();

        await using var connection = new SqliteConnection(DatabasePathProvider.BuildConnectionString(_databasePath));
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='StudySets';";
        var tableName = await command.ExecuteScalarAsync() as string;

        Assert.Equal("StudySets", tableName);
    }

    [Fact]
    public async Task StudySet_CanBeSavedAndRetrievedAcrossConnections()
    {
        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();

        var studySet = new StudySet("基本情報技術者", "午前対策の問題集");

        await using (var writeScope = _serviceProvider.CreateAsyncScope())
        {
            var writeContext = writeScope.ServiceProvider.GetRequiredService<TaneiroDbContext>();
            writeContext.StudySets.Add(studySet);
            await writeContext.SaveChangesAsync();
        }

        await using (var readScope = _serviceProvider.CreateAsyncScope())
        {
            var readContext = readScope.ServiceProvider.GetRequiredService<TaneiroDbContext>();
            var loaded = await readContext.StudySets
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == studySet.Id);

            Assert.NotNull(loaded);
            Assert.Equal(studySet.Id, loaded.Id);
            Assert.Equal("基本情報技術者", loaded.Name);
            Assert.Equal("午前対策の問題集", loaded.Description);
            Assert.Equal(studySet.CreatedAtUtc, loaded.CreatedAtUtc);
            Assert.Equal(studySet.UpdatedAtUtc, loaded.UpdatedAtUtc);
        }
    }

    [Fact]
    public async Task StudySet_ModelMetadataAndNotNullConstraintAreEnforced()
    {
        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();

        await using var scope = _serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TaneiroDbContext>();

        var entityType = dbContext.Model.FindEntityType(typeof(StudySet));
        Assert.NotNull(entityType);

        var nameProperty = entityType.FindProperty(nameof(StudySet.Name));
        var descriptionProperty = entityType.FindProperty(nameof(StudySet.Description));

        Assert.NotNull(nameProperty);
        Assert.False(nameProperty.IsNullable);
        Assert.Equal(StudySet.NameMaxLength, nameProperty.GetMaxLength());

        Assert.NotNull(descriptionProperty);
        Assert.True(descriptionProperty.IsNullable);
        Assert.Equal(StudySet.DescriptionMaxLength, descriptionProperty.GetMaxLength());

        await using var connection = new SqliteConnection(DatabasePathProvider.BuildConnectionString(_databasePath));
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO StudySets (Id, Name, Description, CreatedAtUtc, UpdatedAtUtc)
            VALUES ($id, NULL, NULL, $now, $now);
            """;
        command.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
        command.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("O"));

        await Assert.ThrowsAsync<SqliteException>(() => command.ExecuteNonQueryAsync());
    }

    [Fact]
    public async Task InitializeAsync_Seeds11SystemCategoriesIdempotentlyAndRestoresMissing()
    {
        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();
        await initializer.InitializeAsync();

        await using (var scope = _serviceProvider.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<TaneiroDbContext>();
            var categories = await dbContext.Categories.AsNoTracking().ToListAsync();

            Assert.Equal(11, categories.Count);
            Assert.All(categories, c => Assert.True(c.IsSystem));

            // 1件欠損させた上で再初期化し、不足分のみ補完されること、およびユーザーカテゴリが保持されることを確認
            var target = categories.First();
            await dbContext.Categories.Where(x => x.Id == target.Id).ExecuteDeleteAsync();
            dbContext.Categories.Add(new Category("ユーザー独自"));
            await dbContext.SaveChangesAsync();
        }

        await initializer.InitializeAsync();

        await using (var verifyScope = _serviceProvider.CreateAsyncScope())
        {
            var dbContext = verifyScope.ServiceProvider.GetRequiredService<TaneiroDbContext>();
            var categories = await dbContext.Categories.AsNoTracking().ToListAsync();

            Assert.Equal(12, categories.Count);
            Assert.Equal(11, categories.Count(c => c.IsSystem));
            Assert.Single(categories, c => !c.IsSystem && c.Name == "ユーザー独自");
        }
    }

    [Fact]
    public async Task InitializeAsync_UpgradesFromInitialCreatePreservingExistingStudySets()
    {
        DatabasePathProvider.EnsureDirectoryExists(_databasePath);

        await using (var initialScope = _serviceProvider.CreateAsyncScope())
        {
            var dbContext = initialScope.ServiceProvider.GetRequiredService<TaneiroDbContext>();
            var migrator = dbContext.GetService<IMigrator>();
            await migrator.MigrateAsync("20261208000000_InitialCreate");

            await using var connection = new SqliteConnection(DatabasePathProvider.BuildConnectionString(_databasePath));
            await connection.OpenAsync();
            await using var insertCommand = connection.CreateCommand();
            insertCommand.CommandText = """
                INSERT INTO StudySets (Id, Name, Description, CreatedAtUtc, UpdatedAtUtc)
                VALUES ($id, '既存セット', 'Phase 3-3 データ', $now, $now);
                """;
            insertCommand.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
            insertCommand.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("O"));
            await insertCommand.ExecuteNonQueryAsync();
        }

        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();

        await using var verifyScope = _serviceProvider.CreateAsyncScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<TaneiroDbContext>();

        var loaded = await verifyContext.StudySets.AsNoTracking().SingleAsync();
        Assert.Equal("既存セット", loaded.Name);
        Assert.Equal("Phase 3-3 データ", loaded.Description);
        Assert.Null(loaded.CategoryId);
        Assert.Equal(10, loaded.Settings.DefaultQuestionCount);
        Assert.Equal(QuestionOrder.Sequential, loaded.Settings.QuestionOrder);
        Assert.Null(loaded.Settings.TimeLimitSeconds);

        // Down / Up 整合性の確認
        var verifyMigrator = verifyContext.GetService<IMigrator>();
        await verifyMigrator.MigrateAsync("20261208000000_InitialCreate");
        await verifyMigrator.MigrateAsync();

        var afterRoundTrip = await verifyContext.StudySets.AsNoTracking().SingleAsync();
        Assert.Equal("既存セット", afterRoundTrip.Name);
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
        SqliteConnection.ClearAllPools();

        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }
}

