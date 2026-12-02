using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Localization;

namespace TestingERP.AccessControl;

public class ErpPageActionDefinition
{
    public string Action { get; set; } = default!;

    public string PermissionName { get; set; } = default!;

    public string DisplayName { get; set; } = default!;
}

public class ErpPageDefinition
{
    public string ModuleName { get; set; } = default!;

    public string ModuleDisplayName { get; set; } = default!;

    public string PageName { get; set; } = default!;

    public string DisplayName { get; set; } = default!;

    public List<ErpPageActionDefinition> Actions { get; set; } = new();
}

/// <summary>
/// Reads the page permissions (marked with <see cref="ErpPageMetadata.IsPage"/>)
/// and exposes them as modules and pages. The menu, the host feature screen and
/// the tenant permission screen all use this single source of truth.
/// </summary>
public interface IErpPageRegistry
{
    Task<List<ErpPageDefinition>> GetPagesAsync();
}

public class ErpPageRegistry : IErpPageRegistry, ITransientDependency
{
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;
    private readonly IStringLocalizerFactory _stringLocalizerFactory;

    public ErpPageRegistry(
        IPermissionDefinitionManager permissionDefinitionManager,
        IStringLocalizerFactory stringLocalizerFactory)
    {
        _permissionDefinitionManager = permissionDefinitionManager;
        _stringLocalizerFactory = stringLocalizerFactory;
    }

    public async Task<List<ErpPageDefinition>> GetPagesAsync()
    {
        var result = new List<ErpPageDefinition>();

        foreach (var group in await _permissionDefinitionManager.GetGroupsAsync())
        {
            var moduleDisplayName = Localize(group.DisplayName, group.Name);

            foreach (var pagePermission in group.GetPermissionsWithChildren().Where(IsPage))
            {
                var page = new ErpPageDefinition
                {
                    ModuleName = group.Name,
                    ModuleDisplayName = moduleDisplayName,
                    PageName = pagePermission.Name,
                    DisplayName = Localize(pagePermission.DisplayName, pagePermission.Name)
                };

                foreach (var action in ErpPageActions.All)
                {
                    var actionPermission = pagePermission.Children.FirstOrDefault(
                        child => child.Name == ErpPageActions.For(pagePermission.Name, action));

                    if (actionPermission == null)
                    {
                        continue;
                    }

                    page.Actions.Add(new ErpPageActionDefinition
                    {
                        Action = action,
                        PermissionName = actionPermission.Name,
                        DisplayName = Localize(actionPermission.DisplayName, action)
                    });
                }

                result.Add(page);
            }
        }

        return result;
    }

    private string Localize(ILocalizableString? value, string fallback)
    {
        if (value == null)
        {
            return fallback;
        }

        var localized = value.Localize(_stringLocalizerFactory);
        return string.IsNullOrWhiteSpace(localized) ? fallback : localized;
    }

    private static bool IsPage(PermissionDefinition permission)
    {
        return permission.Properties.TryGetValue(ErpPageMetadata.IsPage, out var isPage) &&
               isPage is true;
    }
}
