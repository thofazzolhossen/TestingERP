namespace Sales.Permissions;

public static class SalesPermissions
{
    public const string GroupName = "Sales";

    public static class SalesList
    {
        public const string Default = GroupName + ".SalesList";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }
}
