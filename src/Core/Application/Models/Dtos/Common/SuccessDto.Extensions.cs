namespace Application.Models.Dtos.Common;

public partial record SuccessDto
{
    public static SuccessDto Create(ILocalizationService localizer) =>
        new(localizer.Get(CommonMessageLocalizationKeys.Created));

    public static SuccessDto Update(ILocalizationService localizer) =>
        new(localizer.Get(CommonMessageLocalizationKeys.Updated));

    public static SuccessDto Delete(ILocalizationService localizer) =>
        new(localizer.Get(CommonMessageLocalizationKeys.Deleted));
}
