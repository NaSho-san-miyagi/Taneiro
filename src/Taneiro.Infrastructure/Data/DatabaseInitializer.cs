using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Taneiro.Infrastructure.Data;

/// <summary>
/// アプリケーション起動時のデータベースディレクトリ作成およびマイグレーション適用を行う。
/// </summary>
public sealed class DatabaseInitializer
{
    private readonly DatabaseOptions _databaseOptions;
    private readonly IServiceScopeFactory _scopeFactory;

    public DatabaseInitializer(DatabaseOptions databaseOptions, IServiceScopeFactory scopeFactory)
    {
        _databaseOptions = databaseOptions ?? throw new ArgumentNullException(nameof(databaseOptions));
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        DatabasePathProvider.EnsureDirectoryExists(_databaseOptions.DatabasePath);

        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TaneiroDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}

