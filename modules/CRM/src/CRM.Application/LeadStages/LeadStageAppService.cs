using System;
using CRM.Features;
using CRM.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Features;

namespace CRM.LeadStages;

[RequiresFeature(CRMFeatures.Enable)]
[Authorize]
public class LeadStageAppService :
    CrudAppService<
        LeadStage,
        LeadStageDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateLeadStageDto>,
    ILeadStageAppService
{
    public LeadStageAppService(IRepository<LeadStage, Guid> repository)
        : base(repository)
    {
        CreatePolicyName = CRMPermissions.LeadStages.Create;
        UpdatePolicyName = CRMPermissions.LeadStages.Edit;
        DeletePolicyName = CRMPermissions.LeadStages.Delete;
    }
}
