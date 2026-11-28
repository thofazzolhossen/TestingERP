using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace Account;

[DependsOn(
    typeof(Account.Application.Contracts.AccountApplicationContractsModule),
    typeof(AccountDomainModule),
    typeof(AbpDddApplicationModule)
)]
public class AccountApplicationModule : AbpModule
{
}
