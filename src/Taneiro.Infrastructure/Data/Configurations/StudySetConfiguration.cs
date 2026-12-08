using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taneiro.Domain.Entities;

namespace Taneiro.Infrastructure.Data.Configurations;

/// <summary>
/// StudySet エンティティの EF Core テーブルマッピング設定。
/// </summary>
public sealed class StudySetConfiguration : IEntityTypeConfiguration<StudySet>
{
    public void Configure(EntityTypeBuilder<StudySet> builder)
    {
        builder.ToTable("StudySets");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(StudySet.NameMaxLength);

        builder.Property(x => x.Description)
            .IsRequired(false)
            .HasMaxLength(StudySet.DescriptionMaxLength);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();
    }
}

