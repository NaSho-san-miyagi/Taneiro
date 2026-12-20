namespace Taneiro.Domain.Enums;

/// <summary>
/// 学習時の問題出題順序。
/// </summary>
public enum QuestionOrder
{
    /// <summary>
    /// 登録順に出題します。
    /// </summary>
    Sequential = 0,

    /// <summary>
    /// ランダムに出題します。
    /// </summary>
    Random = 1
}

