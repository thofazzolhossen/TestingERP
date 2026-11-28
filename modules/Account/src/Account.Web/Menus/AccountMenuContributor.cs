using System.Threading.Tasks;
using Volo.Abp.UI.Navigation;

namespace Account.Web.Menus;

public class AccountMenuContributor : IMenuContributor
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
        var accountMenu = new ApplicationMenuItem(
            AccountMenus.GroupName,
            "Account",
            icon: "fa fa-book"
        );

        accountMenu.AddItem(new ApplicationMenuItem(
            AccountMenus.VoucherEntry,
            "Voucher Entry",
            url: "/Account/VoucherEntry",
            icon: "fa fa-receipt"
        ));

        context.Menu.AddItem(accountMenu);

        return Task.CompletedTask;
    }
}
