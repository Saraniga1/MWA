using Application.Abstractions.Helpers;

namespace Api.Services;

public sealed class DateTimeProvider : IDateTimeProvider
{
    private readonly AsyncLocal<DateTime?> _overrideUtcNow = new();

    public DateTime UtcNow => _overrideUtcNow.Value ?? DateTime.UtcNow;

    public void SetRequestUtcNow(DateTime utcNow)
    {
        _overrideUtcNow.Value = utcNow.Kind == DateTimeKind.Utc
            ? utcNow
            : utcNow.ToUniversalTime();
    }

    public void ClearRequestUtcNow()
    {
        _overrideUtcNow.Value = null;
    }
}
