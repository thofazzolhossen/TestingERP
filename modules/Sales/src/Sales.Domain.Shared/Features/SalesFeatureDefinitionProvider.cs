using Sales.Localization;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.Validation.StringValues;

namespace Sales.Features;

public class SalesFeatureDefinitionProvider : FeatureDefinitionProvider
{
    public override void Define(IFeatureDefinitionContext context)
    {
        var group = context.AddGroup(SalesFeatures.GroupName, L("Feature:SalesGroup"));

        var enable = group.AddFeature(
            SalesFeatures.Enable,
            defaultValue: "true",
            displayName: L("Feature:Sales"),
            description: L("Feature:SalesDescription"),
            valueType: new ToggleStringValueType());

        enable.CreateChildFeature(
            SalesFeatures.Pages.SalesList,
            defaultValue: "true",
            displayName: L("Feature:Sales.SalesList"),
            valueType: new ToggleStringValueType());
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SalesResource>(name);
    }
}
