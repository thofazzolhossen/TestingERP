using System.Threading.Tasks;

namespace TestingERP.AccessControl;

public interface IPageAccessChecker
{
    /// <summary>
    /// Returns true when both the module and page features are enabled for the current tenant.
    /// </summary>
    Task<bool> IsPageEnabledAsync(string pagePermission);

    /// <summary>
    /// Returns true when the page feature is enabled and the current user has the page's View permission.
    /// </summary>
    Task<bool> IsPageAccessibleAsync(string pagePermission);

    Task<bool> IsPermissionGrantedAsync(string permissionName);
}
