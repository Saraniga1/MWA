namespace Application.Common.Models.Pagination.Offset;

public partial record OffsetPaginationParam
{
    public void Validate(ILocalizationService localizer)
    {
        if (!PageNumber.HasValue && !PageSize.HasValue)
            return;

        if (!PageNumber.HasValue)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.PageNumberRequiredWhenPageSizeSpecified));

        if (!PageSize.HasValue)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.PageSizeRequiredWhenPageNumberSpecified));

        if (PageNumber <= 0)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.Offset.PageNumberGreaterThanZero));

        if (PageSize <= 0)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.Keyset.PageSizeGreaterThanZero));

        if (PageSize > MaxPageSize)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.Keyset.PageSizeExceedsMax, MaxPageSize));
    }
}
