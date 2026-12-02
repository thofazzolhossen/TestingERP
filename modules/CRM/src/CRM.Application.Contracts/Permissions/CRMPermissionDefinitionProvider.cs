using CRM.Features;
using CRM.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace CRM.Permissions;

public class CRMPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(CRMPermissions.GroupName, L("Permission:CRM"));

        AddViewOnly(group, CRMPermissions.Dashboard.Default, "Permission:Dashboard", CRMFeatures.Pages.Dashboard);

        AddCrud(group, CRMPermissions.Leads.Default, "Permission:Leads", CRMFeatures.Pages.Leads);
        AddViewEdit(group, CRMPermissions.FollowUps.Default, "Permission:FollowUps", CRMFeatures.Pages.FollowUps);
        AddViewEdit(group, CRMPermissions.Deals.Default, "Permission:Deals", CRMFeatures.Pages.Deals);

        AddCrud(group, CRMPermissions.LeadSources.Default, "Permission:LeadSources", CRMFeatures.Pages.LeadSources);
        AddCrud(group, CRMPermissions.CustomerTypes.Default, "Permission:CustomerTypes", CRMFeatures.Pages.CustomerTypes);
        AddCrud(group, CRMPermissions.SalesPipelines.Default, "Permission:SalesPipelines", CRMFeatures.Pages.SalesPipelines);
        AddCrud(group, CRMPermissions.Services.Default, "Permission:Services", CRMFeatures.Pages.Services);
        AddCrud(group, CRMPermissions.LeadStages.Default, "Permission:LeadStages", CRMFeatures.Pages.LeadStages);

        AddViewEdit(group, CRMPermissions.MessengerSettings.Default, "Permission:MessengerSettings", CRMFeatures.Pages.MessengerSettings);
        AddViewEdit(group, CRMPermissions.SheetSettings.Default, "Permission:SheetSettings", CRMFeatures.Pages.SheetSettings);
    }

    private static void AddViewOnly(
        PermissionGroupDefinition group,
        string name,
        string displayNameKey,
        string pageFeature)
    {
        group.AddPermission(name, L(displayNameKey), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);
    }

    private static void AddViewEdit(
        PermissionGroupDefinition group,
        string name,
        string displayNameKey,
        string pageFeature)
    {
        var permission = group.AddPermission(name, L(displayNameKey), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);

        permission.AddChild(name + ".Edit", L("Permission:Edit"), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);
    }

    private static void AddCrud(
        PermissionGroupDefinition group,
        string name,
        string displayNameKey,
        string pageFeature)
    {
        var permission = group.AddPermission(name, L(displayNameKey), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);

        permission.AddChild(name + ".Create", L("Permission:Create"), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);

        permission.AddChild(name + ".Edit", L("Permission:Edit"), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);

        permission.AddChild(name + ".Delete", L("Permission:Delete"), MultiTenancySides.Tenant)
            .RequireFeatures(CRMFeatures.Enable, pageFeature);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CRMResource>(name);
    }
}
