using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Sales.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class SalesDbContext : AbpDbContext<SalesDbContext>
{
    public SalesDbContext(DbContextOptions<SalesDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // No entities yet. Add DbSets and configuration here when Sales data is needed.
    }
}
