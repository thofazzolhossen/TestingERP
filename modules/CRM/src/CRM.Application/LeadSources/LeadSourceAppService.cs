using System;
using CRM.Features;
using CRM.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Features;

namespace CRM.LeadSources;

[RequiresFeature(CRMFeatures.Enable)]
[Authorize]
public class LeadSourceAppService :
    CrudAppService<
        LeadSource,
        LeadSourceDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateLeadSourceDto>,
    ILeadSourceAppService
{
    public LeadSourceAppService(IRepository<LeadSource, Guid> repository)
        : base(repository)
    {
        // Get/GetList stay available for cross-page lookups (e.g. Leads form)
        // once CRM is enabled. Mutating operations require page permissions.
        CreatePolicyName = CRMPermissions.LeadSources.Create;
        UpdatePolicyName = CRMPermissions.LeadSources.Edit;
        DeletePolicyName = CRMPermissions.LeadSources.Delete;
    }
}
