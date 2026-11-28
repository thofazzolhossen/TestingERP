using System.Threading.Tasks;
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
        var salesMenu = new ApplicationMenuItem(
            SalesMenus.GroupName,
            "Sales",
            icon: "fa fa-shopping-cart"
        );

        salesMenu.AddItem(new ApplicationMenuItem(
            SalesMenus.SalesList,
            "Sales List",
            url: "/Sales/SalesList",
            icon: "fa fa-list"
        ));

        context.Menu.AddItem(salesMenu);

        return Task.CompletedTask;
    }
}
