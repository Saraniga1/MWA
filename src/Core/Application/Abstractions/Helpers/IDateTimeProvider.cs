namespace Application.Abstractions.Helpers;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }

    void SetRequestUtcNow(DateTime utcNow);

    void ClearRequestUtcNow();
}
