using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace Sales;

[DependsOn(
    typeof(Sales.Application.Contracts.SalesApplicationContractsModule),
    typeof(SalesDomainModule),
    typeof(AbpDddApplicationModule)
)]
public class SalesApplicationModule : AbpModule
{
}
