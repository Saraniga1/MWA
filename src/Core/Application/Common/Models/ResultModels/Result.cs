namespace Application.Common.Models.ResultModels;

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new ArgumentException();

        if (!isSuccess && error == Error.None)
            throw new ArgumentException();

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public Error Error { get; }

    public static Result Success() => new(true, Error.None);

    public static Result Failure(string code, string message)
        => new(false, new Error(code, message));
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value) : base(true, Error.None)
    {
        _value = value ?? throw new ArgumentNullException(nameof(value));
    }

    private Result(Error error) : base(false, error)
    {
        _value = default;
    }

    public T Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException();

    public static Result<T> Success(T value) => new(value);

    public static new Result<T> Failure(string code, string message)
        => new(new Error(code, message));

    public static implicit operator Result<T>(T value)
        => Success(value);

    public static Result<T> Fail(Error error)
        => Failure(error.Code, error.Message);
}
