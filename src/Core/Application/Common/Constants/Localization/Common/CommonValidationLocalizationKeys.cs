namespace Application.Common.Constants.Localization.Common;

public static class CommonValidationLocalizationKeys
{
    public const string Required = "Common.Validation.Required";
    public const string Invalid = "Common.Validation.Invalid";

    public static class Cursor
    {
        public const string CannotBeNullOrEmpty = "Common.Validation.Cursor.CannotBeNullOrEmpty";
        public const string InvalidBase64 = "Common.Validation.Cursor.InvalidBase64";
        public const string InvalidFormat = "Common.Validation.Cursor.InvalidFormat";
        public const string InvalidKeyPart = "Common.Validation.Cursor.InvalidKeyPart";
        public const string InvalidGuidPart = "Common.Validation.Cursor.InvalidGuidPart";
        public const string CannotConvertNullOrWhitespace = "Common.Validation.Cursor.CannotConvertNullOrWhitespace";
        public const string InvalidGuidValue = "Common.Validation.Cursor.InvalidGuidValue";
        public const string InvalidEnumValue = "Common.Validation.Cursor.InvalidEnumValue";
        public const string CannotConvertValue = "Common.Validation.Cursor.CannotConvertValue";
    }

    public static class Pagination
    {
        public const string PageSizeRequiredWhenPageNumberSpecified = "Common.Validation.Pagination.PageSize.RequiredWhenPageNumberSpecified";
        public const string PageNumberRequiredWhenPageSizeSpecified = "Common.Validation.Pagination.PageNumber.RequiredWhenPageSizeSpecified";

        public static class Offset
        {
            public const string PageNumberGreaterThanZero = "Common.Validation.Pagination.Offset.PageNumber.GreaterThanZero";
        }

        public static class Keyset
        {
            public const string PageSizeGreaterThanZero = "Common.Validation.Pagination.Keyset.PageSize.GreaterThanZero";
            public const string PageSizeExceedsMax = "Common.Validation.Pagination.Keyset.PageSize.ExceedsMax";
            public const string InvalidAfterCursor = "Common.Validation.Pagination.Keyset.After.Invalid";
        }
    }
}
