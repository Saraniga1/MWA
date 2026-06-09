namespace Api.Common.Wrappers;

public interface IApiResponse
{
    bool IsError { get; }
}

public sealed record ApiResponse<T>(
    T? Result,
    ApiError? Error,
    DateTime Timestamp,
    string RequestId) : IApiResponse
{
    public bool IsError => Error is not null;

    public static ApiResponse<T> Success(
        T? result,
        string requestId)
        => new(
            result,
            null,
            DateTime.UtcNow,
            requestId);

    public static ApiResponse<T> Failure(
        ApiError error,
        string requestId)
        => new(
            default,
            error,
            DateTime.UtcNow,
            requestId);
}

public static class ApiResponse
{
    public static ApiResponse<T> Success<T>(T? result, string requestId)
        => ApiResponse<T>.Success(result, requestId);

    public static ApiResponse<object> Failure(ApiError error, string requestId)
        => ApiResponse<object>.Failure(error, requestId);
}
