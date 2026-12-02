using System;
using CRM.Features;
using CRM.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Features;

namespace CRM.Services;

[RequiresFeature(CRMFeatures.Enable)]
[Authorize]
public class ServiceAppService :
    CrudAppService<
        Service,
        ServiceDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateServiceDto>,
    IServiceAppService
{
    public ServiceAppService(IRepository<Service, Guid> repository)
        : base(repository)
    {
        CreatePolicyName = CRMPermissions.Services.Create;
        UpdatePolicyName = CRMPermissions.Services.Edit;
        DeletePolicyName = CRMPermissions.Services.Delete;
    }
}
