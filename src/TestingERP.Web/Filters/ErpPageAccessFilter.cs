using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using TestingERP.AccessControl;

namespace TestingERP.Web.Filters;

/// <summary>
/// Enforces the host-controlled page feature and the tenant-controlled View
/// permission for Razor Page models marked with <see cref="ErpPageAttribute"/>.
/// </summary>
public class ErpPageAccessFilter : IAsyncPageFilter
{
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        return Task.CompletedTask;
    }

    public async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        var pageAttribute = GetPageAttribute(context);

        if (pageAttribute == null)
        {
            await next();
            return;
        }

        var checker = context.HttpContext.RequestServices
            .GetRequiredService<IPageAccessChecker>();

        if (await checker.IsPageAccessibleAsync(pageAttribute.PagePermission))
        {
            await next();
            return;
        }

        // AJAX calls (for example the messenger widget or a page handler) must
        // receive a real 403 instead of an HTML redirect to the access denied
        // page, otherwise the browser tries to parse a login page as JSON.
        if (IsAjaxRequest(context.HttpContext.Request))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
            return;
        }

        context.Result = context.HttpContext.User.Identity?.IsAuthenticated == true
            ? new ForbidResult()
            : new ChallengeResult();
    }

    private static bool IsAjaxRequest(HttpRequest request)
    {
        if (string.Equals(
                request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return request.Headers.Accept.ToString()
            .Contains("application/json", StringComparison.OrdinalIgnoreCase);
    }

    private static ErpPageAttribute? GetPageAttribute(PageHandlerExecutingContext context)
    {
        var metadataAttribute = context.ActionDescriptor.EndpointMetadata
            .OfType<ErpPageAttribute>()
            .FirstOrDefault();

        if (metadataAttribute != null)
        {
            return metadataAttribute;
        }

        if (context.ActionDescriptor is CompiledPageActionDescriptor descriptor &&
            descriptor.ModelTypeInfo != null)
        {
            var attribute = descriptor.ModelTypeInfo.GetCustomAttribute<ErpPageAttribute>(inherit: true);
            if (attribute != null)
            {
                return attribute;
            }
        }

        if (context.HandlerInstance != null)
        {
            return context.HandlerInstance
                .GetType()
                .GetCustomAttribute<ErpPageAttribute>(inherit: true);
        }

        return null;
    }
}
