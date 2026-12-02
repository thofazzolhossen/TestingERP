using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TestingERP.AccessControl;

/// <summary>
/// Runs <see cref="ErpAdminPermissionSynchronizer"/> once after the application
/// starts, so existing databases receive the new page grants without a manual
/// migration step.
/// </summary>
public class ErpAdminPermissionSeederHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ErpAdminPermissionSeederHostedService> _logger;

    public ErpAdminPermissionSeederHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<ErpAdminPermissionSeederHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var synchronizer = scope.ServiceProvider.GetRequiredService<ErpAdminPermissionSynchronizer>();
            await synchronizer.SyncAsync();
        }
        catch (Exception ex)
        {
            // The database may not be migrated yet. Never prevent the application
            // from starting because of this optional synchronisation.
            _logger.LogWarning(
                ex,
                "Could not synchronise the ERP admin permissions. Run the DbMigrator if the database is not ready.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
