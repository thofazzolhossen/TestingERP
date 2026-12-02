using System;

namespace TestingERP.AccessControl;

/// <summary>
/// Protects a Razor Page with both the host-controlled page feature and the
/// tenant-controlled View permission for that page.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class ErpPageAttribute : Attribute
{
    public string PagePermission { get; }

    public string ViewPermission => ErpPageActions.For(PagePermission, ErpPageActions.View);

    public ErpPageAttribute(string pagePermission)
    {
        if (string.IsNullOrWhiteSpace(pagePermission))
        {
            throw new ArgumentException("Page permission name is required.", nameof(pagePermission));
        }

        PagePermission = pagePermission;
    }
}
