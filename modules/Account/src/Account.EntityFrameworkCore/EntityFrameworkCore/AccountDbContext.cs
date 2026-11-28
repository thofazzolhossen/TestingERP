using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Account.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class AccountDbContext : AbpDbContext<AccountDbContext>
{
    public AccountDbContext(DbContextOptions<AccountDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // No entities yet. Add DbSets and configuration here when Account data is needed.
    }
}
