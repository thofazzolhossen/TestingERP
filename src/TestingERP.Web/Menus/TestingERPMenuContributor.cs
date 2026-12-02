using System.Threading.Tasks;
using TestingERP.Localization;
using TestingERP.MultiTenancy;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;
using Volo.Abp.UI.Navigation;

namespace TestingERP.Web.Menus;

public class TestingERPMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<TestingERPResource>();

        // Home
        context.Menu.AddItem(
            new ApplicationMenuItem(
                TestingERPMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );

        // CRM menus are contributed by CRM.Web (CRMMenuContributor) with permission checks.

        // =========================
        // Administration
        // =========================

        var administration = context.Menu.GetAdministration();

        administration.Order = 6;

        // Administration -> Identity
        administration.SetSubItemOrder(
            IdentityMenuNames.GroupName,
            1
        );

        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(
                TenantManagementMenuNames.GroupName,
                1
            );
        }
        else
        {
            administration.TryRemoveMenuItem(
                TenantManagementMenuNames.GroupName
            );
        }

        administration.SetSubItemOrder(
            SettingManagementMenuNames.GroupName,
            3
        );

        return Task.CompletedTask;
    }
}