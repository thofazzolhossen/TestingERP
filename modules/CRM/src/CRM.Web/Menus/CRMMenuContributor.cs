using System.Threading.Tasks;
using CRM.Features;
using CRM.Localization;
using CRM.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.UI.Navigation;

namespace CRM.Web.Menus;

public class CRMMenuContributor : IMenuContributor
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
        var l = context.GetLocalizer<CRMResource>();

        var crmMenu = new ApplicationMenuItem(
            CRMMenus.GroupName,
            l["Menu:CRM"],
            icon: "fa fa-users",
            order: 2
        ).RequireFeatures(CRMFeatures.Enable);

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.Dashboard,
            l["Menu:Dashboard"],
            url: "/Dashboard",
            icon: "fa fa-tachometer-alt"
        ).RequirePermissions(CRMPermissions.Dashboard.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.Leads,
            l["Menu:Leads"],
            url: "/Leads",
            icon: "fa fa-user-tie"
        ).RequirePermissions(CRMPermissions.Leads.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.FollowUps,
            l["Menu:FollowUps"],
            url: "/FollowUps",
            icon: "fa fa-calendar-check"
        ).RequirePermissions(CRMPermissions.FollowUps.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.Deals,
            l["Menu:Deals"],
            url: "/Deals",
            icon: "fa fa-handshake"
        ).RequirePermissions(CRMPermissions.Deals.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.LeadSources,
            l["Menu:LeadSources"],
            url: "/LeadSources",
            icon: "fa fa-list"
        ).RequirePermissions(CRMPermissions.LeadSources.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.CustomerTypes,
            l["Menu:CustomerTypes"],
            url: "/CustomerTypes",
            icon: "fa fa-id-card"
        ).RequirePermissions(CRMPermissions.CustomerTypes.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.SalesPipelines,
            l["Menu:SalesPipelines"],
            url: "/SalesPipelines",
            icon: "fa fa-filter"
        ).RequirePermissions(CRMPermissions.SalesPipelines.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.Services,
            l["Menu:Services"],
            url: "/Services",
            icon: "fa fa-concierge-bell"
        ).RequirePermissions(CRMPermissions.Services.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.LeadStages,
            l["Menu:LeadStages"],
            url: "/LeadStages",
            icon: "fa fa-layer-group"
        ).RequirePermissions(CRMPermissions.LeadStages.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.Settings,
            l["Menu:MessengerSettings"],
            url: "/Messenger/Settings",
            icon: "fa fa-plug"
        ).RequirePermissions(CRMPermissions.MessengerSettings.Default));

        crmMenu.AddItem(new ApplicationMenuItem(
            CRMMenus.SheetSettings,
            l["Menu:SheetSettings"],
            url: "/Sheets/Settings",
            icon: "fa-brands fa-google-drive"
        ).RequirePermissions(CRMPermissions.SheetSettings.Default));

        context.Menu.AddItem(crmMenu);

        return Task.CompletedTask;
    }
}
