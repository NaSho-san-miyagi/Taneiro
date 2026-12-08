using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taneiro.Domain.Entities;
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

