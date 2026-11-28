using Account.Application;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.Modularity;

namespace Account.Web;

[DependsOn(
    typeof(AccountApplicationModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule)
)]
public class AccountWebModule : AbpModule
{
}
