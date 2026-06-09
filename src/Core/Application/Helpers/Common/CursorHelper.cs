using System.Text;
using System.Text.Json;

namespace Application.Helpers.Common;

public static class CursorHelper
{
    public static string EncodeComposite<TKey>(TKey key, Guid id)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        var keyStr = key is DateTime dt
        ? dt.ToUniversalTime().ToString("O")
        : key.ToString()!;

        var payload = $"{keyStr}|{id}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
    }

    public static (TKey key, Guid id) DecodeComposite<TKey>(string cursor, ILocalizationService localizer)
    {
        if (string.IsNullOrWhiteSpace(cursor))
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Cursor.CannotBeNullOrEmpty), nameof(cursor));

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
        }
        catch (FormatException)
        {
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Cursor.InvalidBase64), nameof(cursor));
        }

        var parts = decoded.Split('|', 2);
        if (parts.Length != 2)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Cursor.InvalidFormat), nameof(cursor));

        TKey key;
        try
        {
            key = ConvertTo<TKey>(parts[0], localizer);
        }
        catch (Exception ex)
        {
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Cursor.InvalidKeyPart), nameof(cursor), ex);
        }

        if (!Guid.TryParse(parts[1], out var id))
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Cursor.InvalidGuidPart), nameof(cursor));

        return (key, id);
    }

    private static T ConvertTo<T>(string value, ILocalizationService localizer)
    {
        var targetType = typeof(T);

        var underlyingType = Nullable.GetUnderlyingType(targetType);
        if (underlyingType != null)
        {
            if (string.IsNullOrWhiteSpace(value))
                return default!;

            targetType = underlyingType;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidCastException(localizer.Get(CommonValidationLocalizationKeys.Cursor.CannotConvertNullOrWhitespace, targetType.Name));
        }

        if (targetType == typeof(Guid))
        {
            if (!Guid.TryParse(value, out var guid))
                throw new InvalidCastException(localizer.Get(CommonValidationLocalizationKeys.Cursor.InvalidGuidValue, value));
            return (T)(object)guid;
        }

        if (targetType.IsEnum)
        {
            if (!Enum.TryParse(targetType, value, out var enumValue))
                throw new InvalidCastException(localizer.Get(CommonValidationLocalizationKeys.Cursor.InvalidEnumValue, value, targetType.Name));
            return (T)enumValue!;
        }

        if (targetType == typeof(DateTime))
        {
            if (!DateTime.TryParse(value, null, System.Globalization.DateTimeStyles.RoundtripKind, out var dt))
                throw new InvalidCastException(localizer.Get(CommonValidationLocalizationKeys.Cursor.CannotConvertValue, value, targetType.Name));

            var utcDt = dt.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dt, DateTimeKind.Utc)
                : dt.ToUniversalTime();

            return (T)(object)utcDt;
        }
        try
        {
            return (T)Convert.ChangeType(value, targetType);
        }
        catch (Exception ex)
        {
            throw new InvalidCastException(localizer.Get(CommonValidationLocalizationKeys.Cursor.CannotConvertValue, value, targetType.Name), ex);
        }
    }
}
