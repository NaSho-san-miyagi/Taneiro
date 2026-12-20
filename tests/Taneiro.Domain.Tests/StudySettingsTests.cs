using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.Domain.Tests;

public sealed class StudySettingsTests
{
    [Fact]
    public void Default_HasExpectedValues()
    {
        var settings = StudySettings.Default;

        Assert.Equal(10, settings.DefaultQuestionCount);
        Assert.Equal(QuestionOrder.Sequential, settings.QuestionOrder);
        Assert.Null(settings.TimeLimitSeconds);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Constructor_AcceptsQuestionCountBoundaries(int count)
    {
        var settings = new StudySettings(defaultQuestionCount: count);

        Assert.Equal(count, settings.DefaultQuestionCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Constructor_RejectsOutOfRangeQuestionCount(int invalidCount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new StudySettings(defaultQuestionCount: invalidCount));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(3600)]
    public void Constructor_AcceptsTimeLimitBoundaries(int? timeLimitSeconds)
    {
        var settings = new StudySettings(timeLimitSeconds: timeLimitSeconds);

        Assert.Equal(timeLimitSeconds, settings.TimeLimitSeconds);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(3601)]
    public void Constructor_RejectsOutOfRangeTimeLimit(int invalidTimeLimit)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new StudySettings(timeLimitSeconds: invalidTimeLimit));
    }

    [Fact]
    public void Constructor_RejectsUndefinedQuestionOrder()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new StudySettings(questionOrder: (QuestionOrder)999));
    }

    [Fact]
    public void ValueEquality_MatchesIdenticalValuesAndDistinguishesDifferentValues()
    {
        var first = new StudySettings(20, QuestionOrder.Random, 180);
        var second = new StudySettings(20, QuestionOrder.Random, 180);
        var different = new StudySettings(20, QuestionOrder.Sequential, 180);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());

        Assert.NotEqual(first, different);
        Assert.True(first != different);
    }

    [Fact]
    public void Properties_AreImmutableExternally()
    {
        var properties = typeof(StudySettings).GetProperties();

        foreach (var property in properties)
        {
            Assert.False(property.SetMethod?.IsPublic ?? false, $"{property.Name} に public setter があります。");
        }

        var defaultSettings = StudySettings.Default;
        Assert.Equal(10, defaultSettings.DefaultQuestionCount);
        Assert.Equal(QuestionOrder.Sequential, defaultSettings.QuestionOrder);
        Assert.Null(defaultSettings.TimeLimitSeconds);
    }
}

