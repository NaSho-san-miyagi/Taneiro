using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taneiro.Domain.Entities;

namespace Taneiro.Infrastructure.Data.Configurations;

/// <summary>
/// Category エンティティの EF Core テーブルマッピング設定。
/// </summary>
public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(Category.NameMaxLength);

        builder.Property(x => x.NormalizedName)
            .IsRequired()
            .HasMaxLength(Category.NormalizedNameMaxLength);

        builder.HasIndex(x => x.NormalizedName)
            .IsUnique();

        builder.Property(x => x.IsSystem)
            .IsRequired();

        builder.Property(x => x.SortOrder)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();
    }
}

