using Volo.Abp.Modularity;
using Volo.Abp.Validation;

namespace Sales.Domain.Shared;

[DependsOn(
    typeof(AbpValidationModule)
)]
public class SalesDomainSharedModule : AbpModule
{
}
