using Taneiro.Domain.Entities;

namespace Taneiro.Domain.Tests;

public sealed class CategoryTests
{
    [Fact]
    public void Constructor_TrimsNormalizesAndSetsDefaults()
    {
        // NFD の「が」（か + 濁点）を前後に空白付きで渡す
        var nfdInput = "  \u304B\u3099\u3063\u3053\u3046  ";

        var category = new Category(nfdInput);

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("がっこう", category.Name);
        Assert.Equal("がっこう", category.NormalizedName);
        Assert.False(category.IsSystem);
        Assert.Equal(Category.DefaultUserSortOrder, category.SortOrder);
        Assert.Equal(DateTimeKind.Utc, category.CreatedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, category.UpdatedAtUtc.Kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsWhenNameIsBlank(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new Category(invalidName));
    }

    [Fact]
    public void Constructor_Allows50CharactersAndRejects51Characters()
    {
        var maxName = new string('あ', Category.NameMaxLength);
        var tooLongName = new string('あ', Category.NameMaxLength + 1);

        var category = new Category(maxName);
        Assert.Equal(Category.NameMaxLength, category.Name.Length);

        Assert.Throws<ArgumentException>(() => new Category(tooLongName));
    }

    [Fact]
    public void Constructor_RejectsWhenNormalizedNameExceedsMaxLength()
    {
        // 「㌀」(1文字) は FormKC で「アパート」(4文字) になるため、20文字でも正規化後80文字となり上限50を超える
        var expandedTooLong = new string('㌀', 20);

        Assert.Throws<ArgumentException>(() => new Category(expandedTooLong));
    }

    [Theory]
    [InlineData("it資格", "ＩＴ資格")]
    [InlineData("  abc123  ", "ABC123")]
    [InlineData("ｶﾀｶﾅ", "カタカナ")]
    public void ToNormalizedName_ProducesIdenticalKeyAcrossVariants(string first, string second)
    {
        Assert.Equal(Category.ToNormalizedName(first), Category.ToNormalizedName(second));
    }

    [Fact]
    public void Rename_UpdatesUserCategory()
    {
        var category = new Category("旧カテゴリ");
        var createdAt = category.CreatedAtUtc;

        category.Rename("  新カテゴリ  ");

        Assert.Equal("新カテゴリ", category.Name);
        Assert.Equal("新カテゴリ", category.NormalizedName);
        Assert.Equal(createdAt, category.CreatedAtUtc);
        Assert.True(category.UpdatedAtUtc >= createdAt);
    }

    [Fact]
    public void SystemCategory_CannotBeRenamedOrDeleted()
    {
        var systemId = Guid.NewGuid();
        var systemCategory = Category.CreateSystem(systemId, "英語", 3);

        Assert.Equal(systemId, systemCategory.Id);
        Assert.True(systemCategory.IsSystem);
        Assert.Equal(3, systemCategory.SortOrder);

        Assert.Throws<InvalidOperationException>(() => systemCategory.Rename("英語2"));
        Assert.Throws<InvalidOperationException>(() => systemCategory.EnsureDeletable());
    }

    [Fact]
    public void CreateSystem_ThrowsWhenIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => Category.CreateSystem(Guid.Empty, "国語", 1));
    }

    [Fact]
    public void CreateUser_CreatesNonSystemCategoryWithSpecifiedIdAndSortOrder()
    {
        var userId = Guid.NewGuid();

        var category = Category.CreateUser(userId, "  資格メモ  ", 120);

        Assert.Equal(userId, category.Id);
        Assert.Equal("資格メモ", category.Name);
        Assert.Equal(Category.ToNormalizedName("資格メモ"), category.NormalizedName);
        Assert.False(category.IsSystem);
        Assert.Equal(120, category.SortOrder);
    }

    [Fact]
    public void CreateUser_ThrowsWhenIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => Category.CreateUser(Guid.Empty, "独自カテゴリ"));
    }

    [Fact]
    public void UserCategory_CanBeRenamedAndDeleted()
    {
        var category = Category.CreateUser(Guid.NewGuid(), "削除可能カテゴリ");

        category.Rename("変更後カテゴリ");
        var exception = Record.Exception(() => category.EnsureDeletable());

        Assert.Equal("変更後カテゴリ", category.Name);
        Assert.Null(exception);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ToNormalizedName_RejectsBlankInput(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => Category.ToNormalizedName(invalidName));
    }

    [Fact]
    public void ToNormalizedName_RejectsExceeding50Characters()
    {
        var tooLongName = new string('あ', Category.NameMaxLength + 1);

        Assert.Throws<ArgumentException>(() => Category.ToNormalizedName(tooLongName));
    }
}

