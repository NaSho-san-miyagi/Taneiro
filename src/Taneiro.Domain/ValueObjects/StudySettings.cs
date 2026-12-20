using Taneiro.Domain.Enums;

namespace Taneiro.Domain.ValueObjects;

/// <summary>
/// 学習セットごとの学習設定を表す値オブジェクト。
/// </summary>
public sealed class StudySettings : IEquatable<StudySettings>
{
    public const int DefaultQuestionCountValue = 10;
    public const int MinQuestionCount = 1;
    public const int MaxQuestionCount = 100;
    public const int MinTimeLimitSeconds = 1;
    public const int MaxTimeLimitSeconds = 3600;

    private StudySettings()
    {
        DefaultQuestionCount = DefaultQuestionCountValue;
        QuestionOrder = QuestionOrder.Sequential;
        TimeLimitSeconds = null;
    }

    public StudySettings(
        int defaultQuestionCount = DefaultQuestionCountValue,
        QuestionOrder questionOrder = QuestionOrder.Sequential,
        int? timeLimitSeconds = null)
    {
        if (defaultQuestionCount is < MinQuestionCount or > MaxQuestionCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(defaultQuestionCount),
                defaultQuestionCount,
                $"デフォルト出題数は{MinQuestionCount}〜{MaxQuestionCount}の範囲で指定してください。");
        }

        if (!Enum.IsDefined(questionOrder))
        {
            throw new ArgumentOutOfRangeException(
                nameof(questionOrder),
                questionOrder,
                "不正な出題順序が指定されました。");
        }

        if (timeLimitSeconds is < MinTimeLimitSeconds or > MaxTimeLimitSeconds)
        {
            throw new ArgumentOutOfRangeException(
                nameof(timeLimitSeconds),
                timeLimitSeconds,
                $"制限時間は未設定、または{MinTimeLimitSeconds}〜{MaxTimeLimitSeconds}秒の範囲で指定してください。");
        }

        DefaultQuestionCount = defaultQuestionCount;
        QuestionOrder = questionOrder;
        TimeLimitSeconds = timeLimitSeconds;
    }

    public static StudySettings Default => new();

    public int DefaultQuestionCount { get; private set; }

    public QuestionOrder QuestionOrder { get; private set; }

    public int? TimeLimitSeconds { get; private set; }

    public bool Equals(StudySettings? other)
    {
        if (other is null)
        {
            return false;
        }

        return DefaultQuestionCount == other.DefaultQuestionCount
            && QuestionOrder == other.QuestionOrder
            && TimeLimitSeconds == other.TimeLimitSeconds;
    }

    public override bool Equals(object? obj) => Equals(obj as StudySettings);

    public override int GetHashCode() =>
        HashCode.Combine(DefaultQuestionCount, QuestionOrder, TimeLimitSeconds);

    public static bool operator ==(StudySettings? left, StudySettings? right) => Equals(left, right);

    public static bool operator !=(StudySettings? left, StudySettings? right) => !Equals(left, right);
}

