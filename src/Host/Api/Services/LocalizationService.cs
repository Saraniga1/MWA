using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;

using Application.Abstractions.Localization;

using Microsoft.Extensions.Localization;

namespace Api.Services;

public sealed class LocalizationService(IStringLocalizerFactory factory) : ILocalizationService
{
    private const string DefaultResourceName = "DomainResource";

    private readonly IStringLocalizerFactory _factory = factory;
    private readonly string _assemblyName = Assembly.GetExecutingAssembly().GetName().Name!;
    private readonly ConcurrentDictionary<string, IStringLocalizer> _localizers = new();

    public string this[string key] => Get(key);

    public string Get(string key)
    {
        return GetInternal(key, null);
    }

    public string Get(string key, params object[] arguments)
    {
        return GetInternal(key, arguments);
    }

    private string GetInternal(string key, object[]? arguments)
    {
        if (string.IsNullOrWhiteSpace(key))
            return key;

        var localizer = ResolveLocalizerByKey(key);

        var value = arguments == null
            ? localizer[key]
            : localizer[key, arguments];

        if (!value.ResourceNotFound)
            return value;

        using (new CultureScope("en"))
        {
            value = arguments == null
                ? localizer[key]
                : localizer[key, arguments];

            if (!value.ResourceNotFound)
                return value;
        }

        return key;
    }

    private IStringLocalizer GetLocalizer(string resourceName)
    {
        return _localizers.GetOrAdd(resourceName, name => _factory.Create(name, _assemblyName));
    }

    private IStringLocalizer ResolveLocalizerByKey(string key)
    {
        var parts = key.Split('.', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length >= 2)
        {
            var module = parts[0];
            var type = parts[1];

            var resourceClass = $"{module}{type}Resource";
            var fullName = $"{_assemblyName}.Resources.{module}.{resourceClass}";

            return GetLocalizer(fullName);
        }

        return GetLocalizer($"{_assemblyName}.Resources.Common.{DefaultResourceName}");
    }
}

public sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _originalCulture;
    private readonly CultureInfo _originalUICulture;

    public CultureScope(string culture)
    {
        _originalCulture = CultureInfo.CurrentCulture;
        _originalUICulture = CultureInfo.CurrentUICulture;

        var newCulture = new CultureInfo(culture);

        CultureInfo.CurrentCulture = newCulture;
        CultureInfo.CurrentUICulture = newCulture;
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _originalCulture;
        CultureInfo.CurrentUICulture = _originalUICulture;
    }
}
