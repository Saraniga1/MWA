namespace Application.Abstractions.Localization;

public interface ILocalizationService
{
    string this[string key] { get; }

    string Get(string key);

    string Get(string key, params object[] arguments);
}
