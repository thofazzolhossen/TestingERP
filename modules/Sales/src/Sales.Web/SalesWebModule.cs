using Sales.Application;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.Modularity;

namespace Sales.Web;

[DependsOn(
    typeof(SalesApplicationModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule)
)]
public class SalesWebModule : AbpModule
{
}
