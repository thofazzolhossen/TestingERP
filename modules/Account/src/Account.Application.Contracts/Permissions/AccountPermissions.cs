using TestingERP.AccessControl;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Account.Permissions;

public static class AccountPermissions
{
    public const string GroupName = "Account";

    public static class VoucherEntry
    {
        public const string Page = GroupName + ".VoucherEntry";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }
}

public class AccountPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(
            AccountPermissions.GroupName,
            new FixedLocalizableString("Account"));

        var page = group.AddPermission(
                AccountPermissions.VoucherEntry.Page,
                new FixedLocalizableString("Voucher Entry"),
                MultiTenancySides.Tenant)
            .WithProperty(ErpPageMetadata.IsPage, true)
            .WithProperty(ErpPageMetadata.ModuleFeature, AccountPermissions.GroupName);

        foreach (var action in ErpPageActions.All)
        {
            page.AddChild(
                ErpPageActions.For(AccountPermissions.VoucherEntry.Page, action),
                new FixedLocalizableString($"Voucher Entry - {action}"),
                MultiTenancySides.Tenant);
        }
    }
}
