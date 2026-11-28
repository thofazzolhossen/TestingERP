using Volo.Abp.Modularity;
using Volo.Abp.Validation;

namespace Account.Domain.Shared;

[DependsOn(
    typeof(AbpValidationModule)
)]
public class AccountDomainSharedModule : AbpModule
{
}
