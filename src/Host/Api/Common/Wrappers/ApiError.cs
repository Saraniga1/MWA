namespace Api.Common.Wrappers;

public sealed record ApiError(
    string Title,
    string Detail,
    int Status,
    string Code,
    DateTime Timestamp)
{
    public IReadOnlyDictionary<string, object?> Extensions { get; init; }
        = new Dictionary<string, object?>();

    public static ApiError Create(
        string title,
        string detail,
        int status,
        string code)
        => new(title, detail, status, code, DateTime.UtcNow);

    public ApiError AddExtension(string key, object? value)
    {
        var copy = new Dictionary<string, object?>(Extensions)
        {
            [key] = value
        };

        return this with { Extensions = copy };
    }

    public ApiError WithValidationErrors(
       IDictionary<string, string[]> errors)
    {
        return AddExtension("errors", errors);
    }
}
