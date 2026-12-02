using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.Modularity;

namespace TestingERP.AccessControl;

[DependsOn(
    typeof(AbpAuthorizationModule),
    typeof(AbpFeaturesModule)
)]
public class TestingERPAccessControlModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddTransient<IPageAccessChecker, PageAccessChecker>();
        context.Services.AddTransient<IErpPageRegistry, ErpPageRegistry>();

        context.Services.AddTransient<ErpPagePermissionValueProvider>();
        context.Services.Configure<AbpPermissionOptions>(options =>
        {
            options.ValueProviders.Add(typeof(ErpPagePermissionValueProvider));
        });

        context.Services.AddTransient<ErpAdminPermissionSynchronizer>();
        context.Services.AddHostedService<ErpAdminPermissionSeederHostedService>();
    }
}
