using System;
using CRM.Features;
using CRM.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Features;

namespace CRM.SalesPipelines;

[RequiresFeature(CRMFeatures.Enable)]
[Authorize]
public class SalesPipelineAppService :
    CrudAppService<
        SalesPipeline,
        SalesPipelineDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateSalesPipelineDto>,
    ISalesPipelineAppService
{
    public SalesPipelineAppService(IRepository<SalesPipeline, Guid> repository)
        : base(repository)
    {
        CreatePolicyName = CRMPermissions.SalesPipelines.Create;
        UpdatePolicyName = CRMPermissions.SalesPipelines.Edit;
        DeletePolicyName = CRMPermissions.SalesPipelines.Delete;
    }
}
