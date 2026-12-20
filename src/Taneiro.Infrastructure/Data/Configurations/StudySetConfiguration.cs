using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;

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

        builder.Property(x => x.CategoryId)
            .IsRequired(false);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.CategoryId);

        builder.OwnsOne(x => x.Settings, settings =>
        {
            settings.Property(s => s.DefaultQuestionCount)
                .HasColumnName("DefaultQuestionCount")
                .IsRequired()
                .HasDefaultValue(StudySettings.DefaultQuestionCountValue);

            settings.Property(s => s.QuestionOrder)
                .HasColumnName("QuestionOrder")
                .HasConversion<int>()
                .IsRequired()
                .HasDefaultValue(QuestionOrder.Sequential);

            settings.Property(s => s.TimeLimitSeconds)
                .HasColumnName("TimeLimitSeconds")
                .IsRequired(false);
        });

        builder.Navigation(x => x.Settings)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();
    }
}
