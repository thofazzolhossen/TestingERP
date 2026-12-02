namespace Sales.Features;

/// <summary>
/// Host-managed feature catalog for the Sales module.
/// Mirror this pattern when adding new modules/pages.
/// </summary>
public static class SalesFeatures
{
    public const string GroupName = "Sales";
    public const string Enable = GroupName + ".Enable";

    public static class Pages
    {
        public const string SalesList = GroupName + ".SalesList";
    }
}
