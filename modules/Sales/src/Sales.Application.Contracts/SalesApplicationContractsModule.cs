using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace Sales.Application.Contracts;

[DependsOn(
    typeof(Sales.Domain.Shared.SalesDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
)]
public class SalesApplicationContractsModule : AbpModule
{
}
