using System.Text;

namespace Taneiro.Domain.Entities;

/// <summary>
/// 学習セットのカテゴリを表すドメインエンティティ。
/// </summary>
public sealed class Category
{
    public const int NameMaxLength = 50;
    public const int NormalizedNameMaxLength = 50;
    public const int DefaultUserSortOrder = 100;

    private Category()
    {
        Name = string.Empty;
        NormalizedName = string.Empty;
    }

    public Category(string name, int sortOrder = DefaultUserSortOrder)
    {
        var (displayName, normalizedName) = ValidateAndNormalize(name);

        Id = Guid.NewGuid();
        Name = displayName;
        NormalizedName = normalizedName;
        IsSystem = false;
        SortOrder = sortOrder;

        var utcNow = DateTime.UtcNow;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    private Category(Guid id, string displayName, string normalizedName, bool isSystem, int sortOrder)
    {
        Id = id;
        Name = displayName;
        NormalizedName = normalizedName;
        IsSystem = isSystem;
        SortOrder = sortOrder;

        var utcNow = DateTime.UtcNow;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string NormalizedName { get; private set; }

    public bool IsSystem { get; private set; }

    public int SortOrder { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public static Category CreateSystem(Guid id, string name, int sortOrder) =>
        Create(id, name, isSystem: true, sortOrder);

    public static Category CreateUser(Guid id, string name, int sortOrder = DefaultUserSortOrder) =>
        Create(id, name, isSystem: false, sortOrder);

    private static Category Create(Guid id, string name, bool isSystem, int sortOrder)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("カテゴリIDは空にできません。", nameof(id));
        }

        var (displayName, normalizedName) = ValidateAndNormalize(name);
        return new Category(id, displayName, normalizedName, isSystem, sortOrder);
    }

    public void Rename(string name)
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("標準カテゴリの名前は変更できません。");
        }

        var (displayName, normalizedName) = ValidateAndNormalize(name);
        Name = displayName;
        NormalizedName = normalizedName;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void EnsureDeletable()
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("標準カテゴリは削除できません。");
        }
    }

    /// <summary>
    /// 重複判定用の正規化カテゴリ名（FormKC + 大文字化）を生成します。
    /// </summary>
    public static string ToNormalizedName(string name)
    {
        var (_, normalizedName) = ValidateAndNormalize(name);
        return normalizedName;
    }

    private static (string DisplayName, string NormalizedName) ValidateAndNormalize(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("カテゴリ名は必須です。", nameof(name));
        }

        var displayName = name.Trim().Normalize(NormalizationForm.FormC);
        if (displayName.Length > NameMaxLength)
        {
            throw new ArgumentException($"カテゴリ名は{NameMaxLength}文字以内で指定してください。", nameof(name));
        }

        var normalizedName = displayName.Normalize(NormalizationForm.FormKC).ToUpperInvariant();
        if (normalizedName.Length > NormalizedNameMaxLength)
        {
            throw new ArgumentException(
                $"正規化後のカテゴリ名が{NormalizedNameMaxLength}文字を超えています。",
                nameof(name));
        }

        return (displayName, normalizedName);
    }
}

