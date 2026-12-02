using System.Threading.Tasks;
using Sales.Localization;
using Sales.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.UI.Navigation;

namespace Sales.Web.Menus;

public class SalesMenuContributor : IMenuContributor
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
        var l = context.GetLocalizer<SalesResource>();

        var salesMenu = new ApplicationMenuItem(
            SalesMenus.GroupName,
            l["Menu:Sales"],
            icon: "fa fa-shopping-cart",
            order: 3
        );

        salesMenu.AddItem(new ApplicationMenuItem(
            SalesMenus.SalesList,
            l["Menu:SalesList"],
            url: "/Sales/SalesList",
            icon: "fa fa-list"
        ).RequirePermissions(SalesPermissions.SalesList.Default));

        context.Menu.AddItem(salesMenu);

        return Task.CompletedTask;
    }
}
