using TestingERP.AccessControl;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace CRM.Permissions;

public class CRMPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(
            CRMPermissions.GroupName,
            new FixedLocalizableString("CRM"));

        AddPage(group, CRMPermissions.LeadSources.Page, "Lead Sources");
        AddPage(group, CRMPermissions.CustomerTypes.Page, "Customer Types");
        AddPage(group, CRMPermissions.SalesPipelines.Page, "Sales Pipelines");
        AddPage(group, CRMPermissions.Services.Page, "Services");
        AddPage(group, CRMPermissions.LeadStages.Page, "Lead Stages");
        AddPage(group, CRMPermissions.Leads.Page, "Leads");
        AddPage(group, CRMPermissions.FollowUps.Page, "Follow-Ups");
        AddPage(group, CRMPermissions.Deals.Page, "Deals");
        AddPage(group, CRMPermissions.Messenger.Page, "Messenger");
        AddPage(group, CRMPermissions.Sheets.Page, "Google Sheets");
        AddPage(group, CRMPermissions.Dashboard.Page, "Dashboard");
    }

    private static void AddPage(
        PermissionGroupDefinition group,
        string pagePermission,
        string displayName)
    {
        var page = group.AddPermission(
                pagePermission,
                new FixedLocalizableString(displayName),
                MultiTenancySides.Tenant)
            .WithProperty(ErpPageMetadata.IsPage, true)
            .WithProperty(ErpPageMetadata.ModuleFeature, CRMPermissions.GroupName);

        foreach (var action in ErpPageActions.All)
        {
            page.AddChild(
                ErpPageActions.For(pagePermission, action),
                new FixedLocalizableString($"{displayName} - {action}"),
                MultiTenancySides.Tenant);
        }
    }
}
