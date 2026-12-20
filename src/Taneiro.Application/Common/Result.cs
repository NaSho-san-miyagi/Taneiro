namespace Taneiro.Application.Common;

public enum OperationErrorKind
{
    Validation,
    NotFound,
    Conflict
}

/// <summary>
/// ユースケースの実行結果を表すシンプルな結果型。
/// </summary>
public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, OperationErrorKind? errorKind, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorKind = errorKind;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }

    public T? Value { get; }

    public OperationErrorKind? ErrorKind { get; }

    public string? ErrorMessage { get; }

    public static Result<T> Success(T value) =>
        new(true, value, null, null);

    public static Result<T> ValidationError(string message) =>
        new(false, default, OperationErrorKind.Validation, message);

    public static Result<T> NotFound(string message) =>
        new(false, default, OperationErrorKind.NotFound, message);

    public static Result<T> Conflict(string message) =>
        new(false, default, OperationErrorKind.Conflict, message);
}

