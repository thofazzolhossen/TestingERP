using TestingERP.AccessControl;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Sales.Permissions;

public static class SalesPermissions
{
    public const string GroupName = "Sales";

    public static class SalesList
    {
        public const string Page = GroupName + ".SalesList";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }
}

public class SalesPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(
            SalesPermissions.GroupName,
            new FixedLocalizableString("Sales"));

        var page = group.AddPermission(
                SalesPermissions.SalesList.Page,
                new FixedLocalizableString("Sales List"),
                MultiTenancySides.Tenant)
            .WithProperty(ErpPageMetadata.IsPage, true)
            .WithProperty(ErpPageMetadata.ModuleFeature, SalesPermissions.GroupName);

        foreach (var action in ErpPageActions.All)
        {
            page.AddChild(
                ErpPageActions.For(SalesPermissions.SalesList.Page, action),
                new FixedLocalizableString($"Sales List - {action}"),
                MultiTenancySides.Tenant);
        }
    }
}
