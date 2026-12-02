using CRM.Localization;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.Validation.StringValues;

namespace CRM.Features;

public class CRMFeatureDefinitionProvider : FeatureDefinitionProvider
{
    public override void Define(IFeatureDefinitionContext context)
    {
        var group = context.AddGroup(CRMFeatures.GroupName, L("Feature:CRMGroup"));

        var enable = group.AddFeature(
            CRMFeatures.Enable,
            defaultValue: "true",
            displayName: L("Feature:CRM"),
            description: L("Feature:CRMDescription"),
            valueType: new ToggleStringValueType());

        AddPage(enable, CRMFeatures.Pages.Dashboard, "Feature:CRM.Dashboard");
        AddPage(enable, CRMFeatures.Pages.Leads, "Feature:CRM.Leads");
        AddPage(enable, CRMFeatures.Pages.FollowUps, "Feature:CRM.FollowUps");
        AddPage(enable, CRMFeatures.Pages.Deals, "Feature:CRM.Deals");
        AddPage(enable, CRMFeatures.Pages.LeadSources, "Feature:CRM.LeadSources");
        AddPage(enable, CRMFeatures.Pages.CustomerTypes, "Feature:CRM.CustomerTypes");
        AddPage(enable, CRMFeatures.Pages.SalesPipelines, "Feature:CRM.SalesPipelines");
        AddPage(enable, CRMFeatures.Pages.Services, "Feature:CRM.Services");
        AddPage(enable, CRMFeatures.Pages.LeadStages, "Feature:CRM.LeadStages");
        AddPage(enable, CRMFeatures.Pages.MessengerSettings, "Feature:CRM.MessengerSettings");
        AddPage(enable, CRMFeatures.Pages.SheetSettings, "Feature:CRM.SheetSettings");
    }

    private static void AddPage(FeatureDefinition parent, string name, string displayNameKey)
    {
        parent.CreateChildFeature(
            name,
            defaultValue: "true",
            displayName: L(displayNameKey),
            valueType: new ToggleStringValueType());
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CRMResource>(name);
    }
}
