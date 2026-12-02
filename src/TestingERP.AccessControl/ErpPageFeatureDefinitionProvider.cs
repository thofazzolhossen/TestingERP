using System.Linq;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.Threading;

namespace TestingERP.AccessControl;

/// <summary>
/// Generates module and page features from permissions marked with
/// <see cref="ErpPageMetadata.IsPage"/>. A module/page only has to be defined
/// once (as a permission), which keeps features and permissions in sync.
/// </summary>
public class ErpPageFeatureDefinitionProvider : FeatureDefinitionProvider
{
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;

    public ErpPageFeatureDefinitionProvider(IPermissionDefinitionManager permissionDefinitionManager)
    {
        _permissionDefinitionManager = permissionDefinitionManager;
    }

    public override void Define(IFeatureDefinitionContext context)
    {
        var permissionGroups = AsyncHelper.RunSync(() => _permissionDefinitionManager.GetGroupsAsync());

        foreach (var permissionGroup in permissionGroups)
        {
            var pagePermissions = permissionGroup
                .GetPermissionsWithChildren()
                .Where(IsPagePermission)
                .ToList();

            if (pagePermissions.Count == 0)
            {
                continue;
            }

            var featureGroup = context.GetGroupOrNull(permissionGroup.Name) ??
                               context.AddGroup(permissionGroup.Name, permissionGroup.DisplayName);

            var moduleFeature = featureGroup.AddFeature(
                permissionGroup.Name,
                defaultValue: "true",
                displayName: permissionGroup.DisplayName ?? new FixedLocalizableString(permissionGroup.Name),
                description: null,
                valueType: null,
                isVisibleToClients: true,
                isAvailableToHost: true);

            moduleFeature.WithProperty(ErpPageMetadata.IsModule, true);

            foreach (var pagePermission in pagePermissions)
            {
                var pageFeature = moduleFeature.CreateChild(
                    pagePermission.Name,
                    defaultValue: "true",
                    displayName: pagePermission.DisplayName ?? new FixedLocalizableString(pagePermission.Name),
                    description: null,
                    valueType: null,
                    isVisibleToClients: true,
                    isAvailableToHost: true);

                pageFeature.WithProperty(ErpPageMetadata.IsPage, true);
                pageFeature.WithProperty(ErpPageMetadata.ModuleFeature, permissionGroup.Name);
            }
        }
    }

    private static bool IsPagePermission(PermissionDefinition permission)
    {
        return permission.Properties.TryGetValue(ErpPageMetadata.IsPage, out var isPage) &&
               isPage is true;
    }
}
