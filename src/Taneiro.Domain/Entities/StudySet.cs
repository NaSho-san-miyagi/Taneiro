using Taneiro.Domain.ValueObjects;

namespace Taneiro.Domain.Entities;

/// <summary>
/// 学習セットを表すドメインエンティティ。
/// </summary>
public sealed class StudySet
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    private StudySet()
    {
        Name = string.Empty;
        Settings = StudySettings.Default;
    }

    public StudySet(
        string name,
        string? description = null,
        Guid? categoryId = null,
        StudySettings? settings = null)
    {
        Id = Guid.NewGuid();
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        CategoryId = ValidateCategoryId(categoryId);
        Settings = settings ?? StudySettings.Default;

        var utcNow = DateTime.UtcNow;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public Guid? CategoryId { get; private set; }

    public Category? Category { get; private set; }

    public StudySettings Settings { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public void Update(string name, string? description)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Update(string name, string? description, Guid? categoryId, StudySettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Name = ValidateName(name);
        Description = ValidateDescription(description);
        CategoryId = ValidateCategoryId(categoryId);
        Settings = settings;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static Guid? ValidateCategoryId(Guid? categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException("カテゴリIDが空のGUIDです。", nameof(categoryId));
        }

        return categoryId;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("学習セット名は必須です。", nameof(name));
        }

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
        {
            throw new ArgumentException($"学習セット名は{NameMaxLength}文字以内で指定してください。", nameof(name));
        }

        return trimmed;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var trimmed = description.Trim();
        if (trimmed.Length > DescriptionMaxLength)
        {
            throw new ArgumentException($"説明は{DescriptionMaxLength}文字以内で指定してください。", nameof(description));
        }

        return trimmed;
    }
}
