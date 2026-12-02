using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestingERP.AccessControl;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;

namespace TestingERP.Web.Pages.AccessControl;

[Authorize]
public class TenantPermissionsModel : TestingERPPageModel
{
    private const string RoleProvider = "R";
    private const string UserProvider = "U";
    private const string ManageRolePermissions = "AbpIdentity.Roles.ManagePermissions";
    private const string ManageUserPermissions = "AbpIdentity.Users.ManagePermissions";
    private const string ViewRoles = "AbpIdentity.Roles";
    private const string ViewUsers = "AbpIdentity.Users";

    private readonly IIdentityRoleAppService _roleAppService;
    private readonly IIdentityUserAppService _userAppService;
    private readonly IPermissionAppService _permissionAppService;
    private readonly IPermissionChecker _permissionChecker;
    private readonly IFeatureChecker _featureChecker;
    private readonly IErpPageRegistry _pageRegistry;
    private readonly ICurrentTenant _currentTenant;

    public TenantPermissionsModel(
        IIdentityRoleAppService roleAppService,
        IIdentityUserAppService userAppService,
        IPermissionAppService permissionAppService,
        IPermissionChecker permissionChecker,
        IFeatureChecker featureChecker,
        IErpPageRegistry pageRegistry,
        ICurrentTenant currentTenant)
    {
        _roleAppService = roleAppService;
        _userAppService = userAppService;
        _permissionAppService = permissionAppService;
        _permissionChecker = permissionChecker;
        _featureChecker = featureChecker;
        _pageRegistry = pageRegistry;
        _currentTenant = currentTenant;
    }

    [BindProperty(SupportsGet = true)]
    public string? Provider { get; set; }

    public List<ProviderOption> ProviderOptions { get; private set; } = new();

    public List<TenantPermissionModule> Modules { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (_currentTenant.Id == null || !await IsAllowedToManageAsync())
        {
            return Forbid();
        }

        await LoadProviderOptionsAsync();

        if (ProviderOptions.Count == 0)
        {
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Provider) ||
            ProviderOptions.All(option => option.Value != Provider))
        {
            Provider = ProviderOptions[0].Value;
        }

        if (!TryParseProvider(Provider, out var providerName, out var providerKey))
        {
            return Page();
        }

        await LoadModulesAsync(providerName, providerKey);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(List<string>? granted)
    {
        if (_currentTenant.Id == null || !await IsAllowedToManageAsync())
        {
            return Forbid();
        }

        await LoadProviderOptionsAsync();

        if (string.IsNullOrWhiteSpace(Provider) ||
            ProviderOptions.All(option => option.Value != Provider) ||
            !TryParseProvider(Provider, out var providerName, out var providerKey))
        {
            TempData["ErrorMessage"] = "Select a valid role or user first.";
            return RedirectToPage();
        }

        var visiblePages = await GetVisiblePagesAsync();
        var managedPermissions = visiblePages
            .SelectMany(page => page.Actions.Select(action => action.PermissionName))
            .ToHashSet(StringComparer.Ordinal);

        var grantedPermissions = (granted ?? new List<string>())
            .Where(managedPermissions.Contains)
            .ToHashSet(StringComparer.Ordinal);

        var updates = managedPermissions
            .Select(name => new UpdatePermissionDto
            {
                Name = name,
                IsGranted = grantedPermissions.Contains(name)
            })
            .ToArray();

        await _permissionAppService.UpdateAsync(
            providerName,
            providerKey,
            new UpdatePermissionsDto { Permissions = updates });

        TempData["SuccessMessage"] = "Page permissions saved for the selected provider.";
        return RedirectToPage(new { provider = Provider });
    }

    private async Task<bool> IsAllowedToManageAsync()
    {
        return await _permissionChecker.IsGrantedAsync(ManageRolePermissions) ||
               await _permissionChecker.IsGrantedAsync(ManageUserPermissions);
    }

    private async Task LoadProviderOptionsAsync()
    {
        if (await _permissionChecker.IsGrantedAsync(ManageRolePermissions) &&
            await _permissionChecker.IsGrantedAsync(ViewRoles))
        {
            var roles = await _roleAppService.GetAllListAsync();

            foreach (var role in roles.Items.OrderBy(role => role.Name))
            {
                ProviderOptions.Add(new ProviderOption
                {
                    Value = $"{RoleProvider}:{role.Name}",
                    Text = $"Role: {role.Name}"
                });
            }
        }

        if (await _permissionChecker.IsGrantedAsync(ManageUserPermissions) &&
            await _permissionChecker.IsGrantedAsync(ViewUsers))
        {
            var users = await _userAppService.GetListAsync(new GetIdentityUsersInput
            {
                MaxResultCount = 1000,
                Sorting = "userName"
            });

            foreach (var user in users.Items.OrderBy(user => user.UserName))
            {
                ProviderOptions.Add(new ProviderOption
                {
                    Value = $"{UserProvider}:{user.Id}",
                    Text = $"User: {user.UserName}"
                });
            }
        }
    }

    private async Task LoadModulesAsync(string providerName, string providerKey)
    {
        var permissionList = await _permissionAppService.GetAsync(providerName, providerKey);

        var grantedPermissions = permissionList.Groups
            .SelectMany(group => group.Permissions)
            .ToDictionary(permission => permission.Name, permission => permission.IsGranted);

        var visiblePages = await GetVisiblePagesAsync();

        foreach (var moduleGroup in visiblePages.GroupBy(page => new
                 {
                     page.ModuleName,
                     page.ModuleDisplayName
                 }))
        {
            var module = new TenantPermissionModule
            {
                Name = moduleGroup.Key.ModuleName,
                DisplayName = moduleGroup.Key.ModuleDisplayName
            };

            foreach (var pageDefinition in moduleGroup)
            {
                var page = new TenantPermissionPage
                {
                    Name = pageDefinition.PageName,
                    DisplayName = pageDefinition.DisplayName
                };

                foreach (var action in pageDefinition.Actions)
                {
                    page.Actions.Add(new TenantPermissionAction
                    {
                        PermissionName = action.PermissionName,
                        DisplayName = action.Action,
                        IsGranted = grantedPermissions.TryGetValue(action.PermissionName, out var isGranted) && isGranted
                    });
                }

                module.Pages.Add(page);
            }

            Modules.Add(module);
        }
    }

    private async Task<List<ErpPageDefinition>> GetVisiblePagesAsync()
    {
        var result = new List<ErpPageDefinition>();

        foreach (var page in await _pageRegistry.GetPagesAsync())
        {
            if (!await _featureChecker.IsEnabledAsync(page.ModuleName) ||
                !await _featureChecker.IsEnabledAsync(page.PageName))
            {
                continue;
            }

            result.Add(page);
        }

        return result;
    }

    private static bool TryParseProvider(
        string? provider,
        out string providerName,
        out string providerKey)
    {
        providerName = string.Empty;
        providerKey = string.Empty;

        if (string.IsNullOrWhiteSpace(provider))
        {
            return false;
        }

        var separatorIndex = provider.IndexOf(':');

        if (separatorIndex <= 0 || separatorIndex == provider.Length - 1)
        {
            return false;
        }

        providerName = provider[..separatorIndex];
        providerKey = provider[(separatorIndex + 1)..];

        return providerName is RoleProvider or UserProvider;
    }

    public class ProviderOption
    {
        public string Value { get; set; } = default!;

        public string Text { get; set; } = default!;
    }

    public class TenantPermissionModule
    {
        public string Name { get; set; } = default!;

        public string DisplayName { get; set; } = default!;

        public List<TenantPermissionPage> Pages { get; set; } = new();
    }

    public class TenantPermissionPage
    {
        public string Name { get; set; } = default!;

        public string DisplayName { get; set; } = default!;

        public List<TenantPermissionAction> Actions { get; set; } = new();
    }

    public class TenantPermissionAction
    {
        public string PermissionName { get; set; } = default!;

        public string DisplayName { get; set; } = default!;

        public bool IsGranted { get; set; }
    }
}
