using System;
using CRM.Features;
using CRM.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Features;

namespace CRM.CustomerTypes;

[RequiresFeature(CRMFeatures.Enable)]
[Authorize]
public class CustomerTypeAppService :
    CrudAppService<
        CustomerType,
        CustomerTypeDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCustomerTypeDto>,
    ICustomerTypeAppService
{
    public CustomerTypeAppService(IRepository<CustomerType, Guid> repository)
        : base(repository)
    {
        CreatePolicyName = CRMPermissions.CustomerTypes.Create;
        UpdatePolicyName = CRMPermissions.CustomerTypes.Edit;
        DeletePolicyName = CRMPermissions.CustomerTypes.Delete;
    }
}
