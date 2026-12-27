namespace MediSphere.Common;

/// <summary>
/// Represents the outcome of an operation — either success with a value, or failure with errors.
/// Used by all Application layer handlers to avoid exception-based control flow for expected failures.
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public IReadOnlyList<string> Errors { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Errors = Array.Empty<string>();
    }

    private Result(string error)
    {
        IsSuccess = false;
        Error = error;
        Errors = new[] { error };
    }

    private Result(IReadOnlyList<string> errors)
    {
        IsSuccess = false;
        Error = errors.FirstOrDefault();
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error) => new(error);
    public static Result<T> Failure(IReadOnlyList<string> errors) => new(errors);

    public TOut Match<TOut>(Func<T, TOut> onSuccess, Func<string, TOut> onFailure)
        => IsSuccess ? onSuccess(Value!) : onFailure(Error!);
}

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public IReadOnlyList<string> Errors { get; }

    private Result()
    {
        IsSuccess = true;
        Errors = Array.Empty<string>();
    }

    private Result(string error)
    {
        IsSuccess = false;
        Error = error;
        Errors = new[] { error };
    }

    private Result(IReadOnlyList<string> errors)
    {
        IsSuccess = false;
        Error = errors.FirstOrDefault();
        Errors = errors;
    }

    public static Result Success() => new();
    public static Result Failure(string error) => new(error);
    public static Result Failure(IReadOnlyList<string> errors) => new(errors);
}
