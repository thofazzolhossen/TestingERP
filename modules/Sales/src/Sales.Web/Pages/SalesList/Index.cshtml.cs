using Microsoft.AspNetCore.Authorization;
using Sales.Permissions;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Sales.Web.Pages.SalesList;

[Authorize(SalesPermissions.SalesList.Default)]
public class IndexModel : AbpPageModel
{
    public void OnGet()
    {
    }
}
