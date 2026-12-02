using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.TenantManagement;
using Volo.Abp.Uow;

namespace TestingERP.AccessControl;

/// <summary>
/// Makes sure the built-in <c>admin</c> role of the host and of every tenant can
/// use the new page permissions. Older databases already have Identity grants but
/// no CRM/Sales/Account page grants, so the missing grants are added once. Manual
/// changes made afterwards are preserved (the synchronizer stops touching a
/// provider as soon as it has at least one page grant).
/// </summary>
public class ErpAdminPermissionSynchronizer : ITransientDependency
{
    private const string AdminRoleName = "admin";
    private const string RoleProviderName = "R";

    private readonly IPermissionDefinitionManager _permissionDefinitionManager;
    private readonly IPermissionGrantRepository _permissionGrantRepository;
    private readonly IPermissionDataSeeder _permissionDataSeeder;
    private readonly ITenantRepository _tenantRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public ErpAdminPermissionSynchronizer(
        IPermissionDefinitionManager permissionDefinitionManager,
        IPermissionGrantRepository permissionGrantRepository,
        IPermissionDataSeeder permissionDataSeeder,
        ITenantRepository tenantRepository,
        ICurrentTenant currentTenant,
        IUnitOfWorkManager unitOfWorkManager)
    {
        _permissionDefinitionManager = permissionDefinitionManager;
        _permissionGrantRepository = permissionGrantRepository;
        _permissionDataSeeder = permissionDataSeeder;
        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public async Task SyncAsync()
    {
        var allPermissions = (await _permissionDefinitionManager.GetGroupsAsync())
            .SelectMany(group => group.GetPermissionsWithChildren())
            .Where(permission => permission.IsEnabled)
            .Select(permission => permission.Name)
            .Distinct()
            .ToArray();

        var pagePermissions = (await _permissionDefinitionManager.GetGroupsAsync())
            .SelectMany(group => group.GetPermissionsWithChildren())
            .Where(IsPagePermission)
            .SelectMany(GetWithChildren)
            .Where(permission => permission.IsEnabled)
            .Select(permission => permission.Name)
            .Distinct()
            .ToArray();

        if (allPermissions.Length == 0)
        {
            return;
        }

        await SeedAsync(null, allPermissions, pagePermissions);

        var tenants = await _tenantRepository.GetListAsync();
        foreach (var tenant in tenants)
        {
            await SeedAsync(tenant.Id, allPermissions, pagePermissions);
        }
    }

    private async Task SeedAsync(Guid? tenantId, string[] allPermissions, string[] pagePermissions)
    {
        using (_currentTenant.Change(tenantId))
        {
            using var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

            var existingGrants = await _permissionGrantRepository.GetListAsync(
                RoleProviderName,
                AdminRoleName);

            if (existingGrants.Count == 0)
            {
                // Brand new tenant: give the admin every permission (same as the
                // default ABP admin experience) so the tenant is usable instantly.
                await _permissionDataSeeder.SeedAsync(
                    RoleProviderName,
                    AdminRoleName,
                    allPermissions,
                    tenantId);
            }
            else if (!existingGrants.Any(grant => pagePermissions.Contains(grant.Name)))
            {
                // Existing tenant (or host) created before page permissions existed:
                // add the page permissions only, keeping the current grants intact.
                await _permissionDataSeeder.SeedAsync(
                    RoleProviderName,
                    AdminRoleName,
                    pagePermissions,
                    tenantId);
            }

            await uow.CompleteAsync();
        }
    }

    private static bool IsPagePermission(PermissionDefinition permission)
    {
        return permission.Properties.TryGetValue(ErpPageMetadata.IsPage, out var isPage) &&
               isPage is true;
    }

    private static IEnumerable<PermissionDefinition> GetWithChildren(PermissionDefinition permission)
    {
        yield return permission;

        foreach (var child in permission.Children)
        {
            foreach (var descendant in GetWithChildren(child))
            {
                yield return descendant;
            }
        }
    }
}
