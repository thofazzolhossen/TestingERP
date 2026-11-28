using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace Account.Application.Contracts;

[DependsOn(
    typeof(Account.Domain.Shared.AccountDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
)]
public class AccountApplicationContractsModule : AbpModule
{
}
