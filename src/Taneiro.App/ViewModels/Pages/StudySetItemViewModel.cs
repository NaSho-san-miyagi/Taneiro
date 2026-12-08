using Taneiro.Domain.Entities;

namespace Taneiro.App.ViewModels.Pages;

public sealed class StudySetItemViewModel
{
    public StudySetItemViewModel(StudySet entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Id = entity.Id;
        Name = entity.Name;
        Description = entity.Description;
        CreatedAtDisplay = $"作成: {entity.CreatedAtUtc.ToLocalTime():yyyy/MM/dd HH:mm}";
        UpdatedAtDisplay = $"更新: {entity.UpdatedAtUtc.ToLocalTime():yyyy/MM/dd HH:mm}";
    }

    public Guid Id { get; }

    public string Name { get; }

    public string? Description { get; }

    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    public string CreatedAtDisplay { get; }

    public string UpdatedAtDisplay { get; }
}

