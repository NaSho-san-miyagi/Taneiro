using Taneiro.App.ViewModels.Dialogs;
using Taneiro.Application.Common;
using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;
using Taneiro.Domain.ValueObjects;

namespace Taneiro.App.Tests;

public sealed class StudySetEditorViewModelTests
{
    [Fact]
    public void Constructor_InitializesCategoryAndStudySettings()
    {
        var category = Category.CreateSystem(Guid.NewGuid(), "英語", 3);
        var settings = new StudySettings(25, QuestionOrder.Random, 600);

        var viewModel = new StudySetEditorViewModel(
            "編集",
            "保存",
            "TOEIC",
            "頻出単語",
            category.Id,
            settings,
            [category],
            request => Task.FromResult(Result<StudySet>.Success(new StudySet(request.Name))));

        Assert.Equal(2, viewModel.CategoryOptions.Count);
        Assert.Equal(category.Id, viewModel.SelectedCategory.Id);
        Assert.Equal("25", viewModel.DefaultQuestionCountText);
        Assert.Equal(QuestionOrder.Random, viewModel.SelectedQuestionOrder.Value);
        Assert.True(viewModel.HasTimeLimit);
        Assert.Equal("600", viewModel.TimeLimitSecondsText);
    }

    [Theory]
    [InlineData("", "10", false, "")]
    [InlineData("有効名", "0", false, "")]
    [InlineData("有効名", "101", false, "")]
    [InlineData("有効名", "abc", false, "")]
    [InlineData("有効名", "10", true, "0")]
    [InlineData("有効名", "10", true, "3601")]
    [InlineData("有効名", "10", true, "abc")]
    public async Task SaveCommand_RejectsInvalidInputWithoutCallingCallback(
        string name,
        string questionCountText,
        bool hasTimeLimit,
        string timeLimitText)
    {
        var callbackInvoked = false;
        var viewModel = new StudySetEditorViewModel(
            "作成",
            "作成",
            name,
            null,
            null,
            StudySettings.Default,
            [],
            _ =>
            {
                callbackInvoked = true;
                return Task.FromResult(Result<StudySet>.Success(new StudySet("dummy")));
            });

        viewModel.DefaultQuestionCountText = questionCountText;
        viewModel.HasTimeLimit = hasTimeLimit;
        viewModel.TimeLimitSecondsText = timeLimitText;

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.False(callbackInvoked);
        Assert.True(viewModel.HasNameError || viewModel.HasQuestionCountError || viewModel.HasTimeLimitError);
    }

    [Fact]
    public async Task SaveCommand_PreservesInputAndShowsSaveErrorOnUnexpectedException()
    {
        var closed = false;
        var viewModel = new StudySetEditorViewModel(
            "作成",
            "作成",
            "英単語",
            "説明文",
            null,
            StudySettings.Default,
            [],
            _ => throw new InvalidOperationException("DB接続エラー"));

        viewModel.RequestClose += _ => closed = true;

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.False(closed);
        Assert.True(viewModel.HasSaveError);
        Assert.Equal("英単語", viewModel.Name);
        Assert.Equal("説明文", viewModel.Description);
    }
}

