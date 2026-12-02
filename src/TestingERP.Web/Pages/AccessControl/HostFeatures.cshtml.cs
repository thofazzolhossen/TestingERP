using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestingERP.AccessControl;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.FeatureManagement;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;

namespace TestingERP.Web.Pages.AccessControl;

[Authorize]
public class HostFeaturesModel : TestingERPPageModel
{
    private const string TenantFeatureProvider = "T";
    private const string ManageFeaturesPermission = "AbpTenantManagement.Tenants.ManageFeatures";

    private readonly ITenantAppService _tenantAppService;
    private readonly IFeatureAppService _featureAppService;
    private readonly IErpPageRegistry _pageRegistry;
    private readonly IPermissionChecker _permissionChecker;
    private readonly ICurrentTenant _currentTenant;

    public HostFeaturesModel(
        ITenantAppService tenantAppService,
        IFeatureAppService featureAppService,
        IErpPageRegistry pageRegistry,
        IPermissionChecker permissionChecker,
        ICurrentTenant currentTenant)
    {
        _tenantAppService = tenantAppService;
        _featureAppService = featureAppService;
        _pageRegistry = pageRegistry;
        _permissionChecker = permissionChecker;
        _currentTenant = currentTenant;
    }

    [BindProperty(SupportsGet = true)]
    public Guid? TenantId { get; set; }

    public List<TenantDto> Tenants { get; private set; } = new();

    public List<HostFeatureModule> Modules { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (_currentTenant.Id != null ||
            !await _permissionChecker.IsGrantedAsync(ManageFeaturesPermission))
        {
            return Forbid();
        }

        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid? tenantId, List<string>? enabledFeatures)
    {
        if (_currentTenant.Id != null ||
            !await _permissionChecker.IsGrantedAsync(ManageFeaturesPermission))
        {
            return Forbid();
        }

        if (tenantId == null)
        {
            TempData["ErrorMessage"] = "Select a tenant first.";
            return RedirectToPage();
        }

        var pages = await _pageRegistry.GetPagesAsync();
        var featureNames = pages
            .Select(page => page.ModuleName)
            .Concat(pages.Select(page => page.PageName))
            .Distinct()
            .ToArray();

        var enabled = (enabledFeatures ?? new List<string>())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var features = featureNames
            .Select(name => new UpdateFeatureDto
            {
                Name = name,
                Value = enabled.Contains(name) ? "true" : "false"
            })
            .ToList();

        await _featureAppService.UpdateAsync(
            TenantFeatureProvider,
            tenantId.Value.ToString(),
            new UpdateFeaturesDto { Features = features });

        TempData["SuccessMessage"] = "Module and page access saved for the tenant.";
        return RedirectToPage(new { tenantId });
    }

    private async Task LoadAsync()
    {
        var tenantList = await _tenantAppService.GetListAsync(
            new GetTenantsInput { MaxResultCount = 1000 });

        Tenants = tenantList.Items.ToList();

        if (TenantId == null)
        {
            return;
        }

        var pages = await _pageRegistry.GetPagesAsync();
        var allowedModules = pages
            .Select(page => page.ModuleName)
            .Distinct()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var featureList = await _featureAppService.GetAsync(
            TenantFeatureProvider,
            TenantId.Value.ToString());

        foreach (var group in featureList.Groups.Where(group => allowedModules.Contains(group.Name)))
        {
            var moduleDefinition = pages.First(page => page.ModuleName == group.Name);
            var moduleFeature = group.Features.FirstOrDefault(
                feature => feature.Name == group.Name && feature.ParentName == null);

            var module = new HostFeatureModule
            {
                Name = group.Name,
                DisplayName = string.IsNullOrWhiteSpace(group.DisplayName)
                    ? moduleDefinition.ModuleDisplayName
                    : group.DisplayName,
                IsEnabled = IsTrue(moduleFeature?.Value)
            };

            foreach (var pageDefinition in pages.Where(page => page.ModuleName == group.Name))
            {
                var pageFeature = group.Features.FirstOrDefault(
                    feature => feature.Name == pageDefinition.PageName);

                module.Pages.Add(new HostFeaturePage
                {
                    Name = pageDefinition.PageName,
                    DisplayName = pageDefinition.DisplayName,
                    IsEnabled = IsTrue(pageFeature?.Value)
                });
            }

            Modules.Add(module);
        }
    }

    private static bool IsTrue(string? value)
    {
        return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }

    public class HostFeatureModule
    {
        public string Name { get; set; } = default!;

        public string DisplayName { get; set; } = default!;

        public bool IsEnabled { get; set; }

        public List<HostFeaturePage> Pages { get; set; } = new();
    }

    public class HostFeaturePage
    {
        public string Name { get; set; } = default!;

        public string DisplayName { get; set; } = default!;

        public bool IsEnabled { get; set; }
    }
}
