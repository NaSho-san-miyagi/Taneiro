using Taneiro.Domain.Entities;

namespace Taneiro.Application.UseCases.StudySets;

internal static class StudySetInputValidator
{
    public static string? Validate(string? name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "学習セット名は必須です。";
        }

        if (name.Trim().Length > StudySet.NameMaxLength)
        {
            return $"学習セット名は{StudySet.NameMaxLength}文字以内で入力してください。";
        }

        if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > StudySet.DescriptionMaxLength)
        {
            return $"説明は{StudySet.DescriptionMaxLength}文字以内で入力してください。";
        }

        return null;
    }
}

