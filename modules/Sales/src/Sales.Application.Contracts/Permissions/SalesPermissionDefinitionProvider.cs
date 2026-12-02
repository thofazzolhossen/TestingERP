using Sales.Features;
using Sales.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Sales.Permissions;

public class SalesPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(SalesPermissions.GroupName, L("Permission:Sales"));

        var salesList = group.AddPermission(
                SalesPermissions.SalesList.Default,
                L("Permission:SalesList"),
                MultiTenancySides.Tenant)
            .RequireFeatures(SalesFeatures.Enable, SalesFeatures.Pages.SalesList);

        salesList.AddChild(SalesPermissions.SalesList.Create, L("Permission:Create"), MultiTenancySides.Tenant)
            .RequireFeatures(SalesFeatures.Enable, SalesFeatures.Pages.SalesList);

        salesList.AddChild(SalesPermissions.SalesList.Edit, L("Permission:Edit"), MultiTenancySides.Tenant)
            .RequireFeatures(SalesFeatures.Enable, SalesFeatures.Pages.SalesList);

        salesList.AddChild(SalesPermissions.SalesList.Delete, L("Permission:Delete"), MultiTenancySides.Tenant)
            .RequireFeatures(SalesFeatures.Enable, SalesFeatures.Pages.SalesList);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SalesResource>(name);
    }
}
