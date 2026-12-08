using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Taneiro.Infrastructure.Data;

/// <summary>
/// EF Core CLI（マイグレーション生成等）用のデザイン時 DbContext ファクトリ。
/// </summary>
public sealed class TaneiroDbContextFactory : IDesignTimeDbContextFactory<TaneiroDbContext>
{
    public TaneiroDbContext CreateDbContext(string[] args)
    {
        var databasePath = DatabasePathProvider.GetDefaultDatabasePath();
        var connectionString = DatabasePathProvider.BuildConnectionString(databasePath);

        var optionsBuilder = new DbContextOptionsBuilder<TaneiroDbContext>();
        optionsBuilder.UseSqlite(connectionString);

        return new TaneiroDbContext(optionsBuilder.Options);
    }
}

