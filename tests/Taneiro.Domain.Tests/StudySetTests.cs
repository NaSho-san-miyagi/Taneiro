using Taneiro.Domain.Entities;

namespace Taneiro.Domain.Tests;

public sealed class StudySetTests
{
    [Fact]
    public void Constructor_SetsPropertiesAndUtcTimestamps()
    {
        var before = DateTime.UtcNow;

        var studySet = new StudySet("  英単語  ", "  基礎単語セット  ");

        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, studySet.Id);
        Assert.Equal("英単語", studySet.Name);
        Assert.Equal("基礎単語セット", studySet.Description);
        Assert.Equal(DateTimeKind.Utc, studySet.CreatedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, studySet.UpdatedAtUtc.Kind);
        Assert.InRange(studySet.CreatedAtUtc, before, after);
        Assert.Equal(studySet.CreatedAtUtc, studySet.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsWhenNameIsBlank(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new StudySet(invalidName));
    }

    [Fact]
    public void Constructor_ThrowsWhenNameExceedsMaxLength()
    {
        var tooLongName = new string('a', StudySet.NameMaxLength + 1);

        Assert.Throws<ArgumentException>(() => new StudySet(tooLongName));
    }

    [Fact]
    public void Constructor_ThrowsWhenDescriptionExceedsMaxLength()
    {
        var tooLongDescription = new string('a', StudySet.DescriptionMaxLength + 1);

        Assert.Throws<ArgumentException>(() => new StudySet("有効な名前", tooLongDescription));
    }

    [Fact]
    public void Update_ChangesPropertiesAndUpdatesTimestamp()
    {
        var studySet = new StudySet("初期名", "初期説明");
        var createdAt = studySet.CreatedAtUtc;

        studySet.Update("更新後の名前", null);

        Assert.Equal("更新後の名前", studySet.Name);
        Assert.Null(studySet.Description);
        Assert.Equal(createdAt, studySet.CreatedAtUtc);
        Assert.True(studySet.UpdatedAtUtc >= createdAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_ThrowsWhenNameIsBlank(string invalidName)
    {
        var studySet = new StudySet("有効な名前");

        Assert.Throws<ArgumentException>(() => studySet.Update(invalidName, null));
    }

    [Fact]
    public void Update_ThrowsWhenNameExceedsMaxLength()
    {
        var studySet = new StudySet("有効な名前");
        var tooLongName = new string('a', StudySet.NameMaxLength + 1);

        Assert.Throws<ArgumentException>(() => studySet.Update(tooLongName, null));
    }

    [Fact]
    public void Update_ThrowsWhenDescriptionExceedsMaxLength()
    {
        var studySet = new StudySet("有効な名前");
        var tooLongDescription = new string('a', StudySet.DescriptionMaxLength + 1);

        Assert.Throws<ArgumentException>(() => studySet.Update("有効な名前", tooLongDescription));
    }
}

