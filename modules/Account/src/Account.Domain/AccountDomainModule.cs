using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Account;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(Account.Domain.Shared.AccountDomainSharedModule)
)]
public class AccountDomainModule : AbpModule
{
}
