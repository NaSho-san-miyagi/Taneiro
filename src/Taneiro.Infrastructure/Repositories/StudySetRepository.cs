using Microsoft.EntityFrameworkCore;
using Taneiro.Application.Repositories;
using Taneiro.Domain.Entities;
using Taneiro.Domain.ValueObjects;
using Taneiro.Infrastructure.Data;

namespace Taneiro.Infrastructure.Repositories;

/// <summary>
/// Entity Framework Core（SQLite）を用いた StudySet リポジトリ実装。
/// </summary>
public sealed class StudySetRepository : IStudySetRepository
{
    private readonly IDbContextFactory<TaneiroDbContext> _dbContextFactory;

    public StudySetRepository(IDbContextFactory<TaneiroDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory ?? throw new ArgumentNullException(nameof(dbContextFactory));
    }

    public async Task<StudySet> CreateAsync(StudySet studySet, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(studySet);

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        dbContext.StudySets.Add(studySet);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (studySet.CategoryId.HasValue)
        {
            await dbContext.Entry(studySet).Reference(x => x.Category).LoadAsync(cancellationToken);
        }

        return studySet;
    }

    public async Task<IReadOnlyList<StudySet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await dbContext.StudySets
            .AsNoTracking()
            .Include(x => x.Category)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<StudySet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await dbContext.StudySets
            .AsNoTracking()
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<StudySet?> UpdateAsync(
        Guid id,
        string name,
        string? description,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var studySet = await dbContext.StudySets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (studySet is null)
        {
            return null;
        }

        studySet.Update(name, description);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (studySet.CategoryId.HasValue)
        {
            await dbContext.Entry(studySet).Reference(x => x.Category).LoadAsync(cancellationToken);
        }

        return studySet;
    }

    public async Task<StudySet?> UpdateAsync(
        Guid id,
        string name,
        string? description,
        Guid? categoryId,
        StudySettings settings,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var studySet = await dbContext.StudySets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (studySet is null)
        {
            return null;
        }

        studySet.Update(name, description, categoryId, settings);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (studySet.CategoryId.HasValue)
        {
            await dbContext.Entry(studySet).Reference(x => x.Category).LoadAsync(cancellationToken);
        }

        return studySet;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var studySet = await dbContext.StudySets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (studySet is null)
        {
            return false;
        }

        dbContext.StudySets.Remove(studySet);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
