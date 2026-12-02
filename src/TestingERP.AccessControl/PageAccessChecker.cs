using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;

namespace TestingERP.AccessControl;

public class PageAccessChecker : IPageAccessChecker
{
    private readonly IFeatureChecker _featureChecker;
    private readonly IPermissionChecker _permissionChecker;

    public PageAccessChecker(
        IFeatureChecker featureChecker,
        IPermissionChecker permissionChecker)
    {
        _featureChecker = featureChecker;
        _permissionChecker = permissionChecker;
    }

    public async Task<bool> IsPageEnabledAsync(string pagePermission)
    {
        var moduleFeature = ErpPageActions.GetModuleFeatureName(pagePermission);

        return await _featureChecker.IsEnabledAsync(moduleFeature) &&
               await _featureChecker.IsEnabledAsync(pagePermission);
    }

    public async Task<bool> IsPageAccessibleAsync(string pagePermission)
    {
        return await IsPageEnabledAsync(pagePermission) &&
               await _permissionChecker.IsGrantedAsync(ErpPageActions.For(pagePermission, ErpPageActions.View));
    }

    public Task<bool> IsPermissionGrantedAsync(string permissionName)
    {
        return _permissionChecker.IsGrantedAsync(permissionName);
    }
}
