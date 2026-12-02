using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestingERP.AccessControl;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.MultiTenancy;

namespace TestingERP.Web.Pages.AccessControl;

/// <summary>
/// Returns the permissions granted to the current user. The result is used by
/// global-scripts.js to hide controls marked with <c>data-permission="..."</c>.
/// The backend always enforces the permissions again, so this endpoint is only
/// a user-interface helper.
/// </summary>
[Authorize]
public class PermissionPayloadModel : TestingERPPageModel
{
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;
    private readonly IPermissionChecker _permissionChecker;

    public PermissionPayloadModel(
        IPermissionDefinitionManager permissionDefinitionManager,
        IPermissionChecker permissionChecker)
    {
        _permissionDefinitionManager = permissionDefinitionManager;
        _permissionChecker = permissionChecker;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var side = CurrentTenant.GetMultiTenancySide();

        var names = (await _permissionDefinitionManager.GetGroupsAsync())
            .SelectMany(group => group.GetPermissionsWithChildren())
            .Where(permission => permission.IsEnabled)
            .Where(permission => (permission.MultiTenancySide & side) == side)
            .Select(permission => permission.Name)
            .Distinct()
            .ToArray();

        if (names.Length == 0)
        {
            return new JsonResult(new { permissions = Array.Empty<string>() });
        }

        var result = await _permissionChecker.IsGrantedAsync(names);

        var granted = result.Result
            .Where(item => item.Value == PermissionGrantResult.Granted)
            .Select(item => item.Key)
            .ToArray();

        Response.Headers.CacheControl = "no-store, no-cache";

        return new JsonResult(new { permissions = granted });
    }
}
