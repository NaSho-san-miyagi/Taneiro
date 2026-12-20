using Microsoft.EntityFrameworkCore;
using Taneiro.Domain.Entities;

namespace Taneiro.Infrastructure.Data;

/// <summary>
/// Taneiro の SQLite データベースコンテキスト。
/// </summary>
public sealed class TaneiroDbContext : DbContext
{
    public TaneiroDbContext(DbContextOptions<TaneiroDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudySet> StudySets => Set<StudySet>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaneiroDbContext).Assembly);
    }
}

