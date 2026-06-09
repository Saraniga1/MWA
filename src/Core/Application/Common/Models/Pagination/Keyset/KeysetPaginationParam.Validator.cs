using Application.Helpers.Common;

namespace Application.Common.Models.Pagination.Keyset;

public partial record KeysetPaginationParam
{
    public void Validate(ILocalizationService localizer)
    {
        if (PageSize <= 0)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.Keyset.PageSizeGreaterThanZero));

        if (PageSize > MaxPageSize)
            throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.Keyset.PageSizeExceedsMax, MaxPageSize));

        if (HasAfter)
        {
            try
            {
                CursorHelper.DecodeComposite<string>(After!, localizer);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(localizer.Get(CommonValidationLocalizationKeys.Pagination.Keyset.InvalidAfterCursor), nameof(After), ex);
            }
        }
    }
}
