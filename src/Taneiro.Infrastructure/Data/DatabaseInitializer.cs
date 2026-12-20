using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taneiro.Domain.Entities;

namespace Taneiro.Infrastructure.Data;

/// <summary>
/// アプリケーション起動時のデータベースディレクトリ作成、マイグレーション適用、および標準カテゴリの冪等シードを行う。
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

        await SeedSystemCategoriesAsync(dbContext, cancellationToken);
    }

    private static async Task SeedSystemCategoriesAsync(TaneiroDbContext dbContext, CancellationToken cancellationToken)
    {
        var existingIds = await dbContext.Categories
            .AsNoTracking()
            .Select(x => x.Id)
            .ToHashSetAsync(cancellationToken);

        var existingNormalizedNames = await dbContext.Categories
            .AsNoTracking()
            .Select(x => x.NormalizedName)
            .ToHashSetAsync(cancellationToken);

        var added = false;

        foreach (var definition in SystemCategoryDefinitions.All)
        {
            if (existingIds.Contains(definition.Id))
            {
                continue;
            }

            var systemCategory = Category.CreateSystem(definition.Id, definition.Name, definition.SortOrder);

            // 同一正規化名を持つ既存ユーザーカテゴリがある場合は、勝手に削除・統合せずシードをスキップする
            if (existingNormalizedNames.Contains(systemCategory.NormalizedName))
            {
                continue;
            }

            dbContext.Categories.Add(systemCategory);
            existingIds.Add(systemCategory.Id);
            existingNormalizedNames.Add(systemCategory.NormalizedName);
            added = true;
        }

        if (added)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
