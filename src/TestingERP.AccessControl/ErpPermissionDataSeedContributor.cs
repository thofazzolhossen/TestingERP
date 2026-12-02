using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.PermissionManagement;

namespace TestingERP.AccessControl;

/// <summary>
/// Grants every defined page action to the built-in admin role. The host admin
/// receives the same grants so the host can configure tenants, while ordinary
/// tenant users still have to be granted permissions explicitly.
/// </summary>
public class ErpPermissionDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private const string AdminRoleName = "admin";
    private const string RoleProviderName = "R";

    private readonly IPermissionDefinitionManager _permissionDefinitionManager;
    private readonly IPermissionDataSeeder _permissionDataSeeder;

    public ErpPermissionDataSeedContributor(
        IPermissionDefinitionManager permissionDefinitionManager,
        IPermissionDataSeeder permissionDataSeeder)
    {
        _permissionDefinitionManager = permissionDefinitionManager;
        _permissionDataSeeder = permissionDataSeeder;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        var permissionGroups = await _permissionDefinitionManager.GetGroupsAsync();

        var pagePermissions = permissionGroups
            .SelectMany(group => group.GetPermissionsWithChildren())
            .Where(IsPagePermission)
            .SelectMany(GetWithChildren)
            .Select(permission => permission.Name)
            .Distinct()
            .ToArray();

        if (pagePermissions.Length == 0)
        {
            return;
        }

        await _permissionDataSeeder.SeedAsync(
            RoleProviderName,
            AdminRoleName,
            pagePermissions,
            context?.TenantId);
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
