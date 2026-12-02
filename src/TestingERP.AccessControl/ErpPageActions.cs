namespace TestingERP.AccessControl;

public static class ErpPageActions
{
    public const string View = "View";
    public const string Create = "Create";
    public const string Edit = "Edit";
    public const string Delete = "Delete";

    public static readonly string[] All = { View, Create, Edit, Delete };

    public static string For(string pagePermission, string action)
    {
        return $"{pagePermission}.{action}";
    }

    public static string GetModuleFeatureName(string pagePermission)
    {
        var separatorIndex = pagePermission.IndexOf('.');
        return separatorIndex > 0
            ? pagePermission[..separatorIndex]
            : pagePermission;
    }
}
