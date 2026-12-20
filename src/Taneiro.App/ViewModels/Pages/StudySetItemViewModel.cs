using Taneiro.Domain.Entities;
using Taneiro.Domain.Enums;

namespace Taneiro.App.ViewModels.Pages;

public sealed class StudySetItemViewModel
{
    public StudySetItemViewModel(StudySet entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Id = entity.Id;
        Name = entity.Name;
        Description = entity.Description;
        HasCategory = entity.Category is not null;
        CategoryDisplay = entity.Category?.Name ?? "未設定";

        var orderText = entity.Settings.QuestionOrder == QuestionOrder.Random ? "ランダム" : "順番";
        var timeText = entity.Settings.TimeLimitSeconds.HasValue
            ? $"{entity.Settings.TimeLimitSeconds.Value}秒"
            : "制限なし";
        SettingsSummaryDisplay = $"出題数: {entity.Settings.DefaultQuestionCount}問 / {orderText} / {timeText}";

        CreatedAtDisplay = $"作成: {entity.CreatedAtUtc.ToLocalTime():yyyy/MM/dd HH:mm}";
        UpdatedAtDisplay = $"更新: {entity.UpdatedAtUtc.ToLocalTime():yyyy/MM/dd HH:mm}";
    }

    public Guid Id { get; }

    public string Name { get; }

    public string? Description { get; }

    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    public bool HasCategory { get; }

    public string CategoryDisplay { get; }

    public string SettingsSummaryDisplay { get; }

    public string CreatedAtDisplay { get; }

    public string UpdatedAtDisplay { get; }
}
