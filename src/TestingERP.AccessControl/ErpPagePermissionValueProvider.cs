using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;

namespace TestingERP.AccessControl;

/// <summary>
/// Host-controlled page features always win. If a page or its module is disabled
/// for the current tenant, every permission belonging to that page is prohibited,
/// even when a role/user has been granted the permission by the tenant.
/// </summary>
public class ErpPagePermissionValueProvider : PermissionValueProvider
{
    public override string Name => "ErpPage";

    private readonly IFeatureChecker _featureChecker;
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;

    public ErpPagePermissionValueProvider(
        IPermissionStore permissionStore,
        IFeatureChecker featureChecker,
        IPermissionDefinitionManager permissionDefinitionManager)
        : base(permissionStore)
    {
        _featureChecker = featureChecker;
        _permissionDefinitionManager = permissionDefinitionManager;
    }

    public override async Task<PermissionGrantResult> CheckAsync(PermissionValueCheckContext context)
    {
        var permission = await _permissionDefinitionManager.GetOrNullAsync(context.Permission.Name);
        if (permission == null)
        {
            return PermissionGrantResult.Undefined;
        }

        var pagePermission = GetPagePermission(permission);
        if (pagePermission == null)
        {
            return PermissionGrantResult.Undefined;
        }

        var moduleFeature = ErpPageActions.GetModuleFeatureName(pagePermission);

        if (!await _featureChecker.IsEnabledAsync(moduleFeature) ||
            !await _featureChecker.IsEnabledAsync(pagePermission))
        {
            return PermissionGrantResult.Prohibited;
        }

        return PermissionGrantResult.Undefined;
    }

    public override async Task<MultiplePermissionGrantResult> CheckAsync(PermissionValuesCheckContext context)
    {
        var result = new MultiplePermissionGrantResult();

        foreach (var permission in context.Permissions)
        {
            var pagePermission = GetPagePermission(permission);

            if (pagePermission == null)
            {
                result.Result[permission.Name] = PermissionGrantResult.Undefined;
                continue;
            }

            var moduleFeature = ErpPageActions.GetModuleFeatureName(pagePermission);

            result.Result[permission.Name] =
                !await _featureChecker.IsEnabledAsync(moduleFeature) ||
                !await _featureChecker.IsEnabledAsync(pagePermission)
                    ? PermissionGrantResult.Prohibited
                    : PermissionGrantResult.Undefined;
        }

        return result;
    }

    private static string? GetPagePermission(PermissionDefinition permission)
    {
        PermissionDefinition? current = permission;

        while (current != null)
        {
            if (current.Properties.TryGetValue(ErpPageMetadata.IsPage, out var isPage) &&
                isPage is true)
            {
                return current.Name;
            }

            current = current.Parent;
        }

        return null;
    }
}
