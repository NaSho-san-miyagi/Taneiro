namespace Taneiro.Infrastructure.Data;

/// <summary>
/// 初期標準カテゴリ（固定 GUID・表示順）の定義。
/// </summary>
public static class SystemCategoryDefinitions
{
    public sealed record Definition(Guid Id, string Name, int SortOrder);

    public static IReadOnlyList<Definition> All { get; } =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111101"), "国語", 1),
        new(Guid.Parse("11111111-1111-1111-1111-111111111102"), "数学", 2),
        new(Guid.Parse("11111111-1111-1111-1111-111111111103"), "英語", 3),
        new(Guid.Parse("11111111-1111-1111-1111-111111111104"), "理科", 4),
        new(Guid.Parse("11111111-1111-1111-1111-111111111105"), "社会", 5),
        new(Guid.Parse("11111111-1111-1111-1111-111111111106"), "語学", 6),
        new(Guid.Parse("11111111-1111-1111-1111-111111111107"), "資格・検定", 7),
        new(Guid.Parse("11111111-1111-1111-1111-111111111108"), "プログラミング・IT", 8),
        new(Guid.Parse("11111111-1111-1111-1111-111111111109"), "芸術・音楽", 9),
        new(Guid.Parse("11111111-1111-1111-1111-111111111110"), "生活・教養", 10),
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "その他", 11)
    ];
}

