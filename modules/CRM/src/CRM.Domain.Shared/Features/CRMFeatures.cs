namespace CRM.Features;

/// <summary>
/// Host-managed feature catalog for the CRM module.
/// Host admins toggle these per tenant via Tenant Management → Features.
/// When disabled, related tenant permissions are hidden and APIs/UI are blocked.
/// </summary>
public static class CRMFeatures
{
    public const string GroupName = "CRM";

    /// <summary>Master switch for the entire CRM module.</summary>
    public const string Enable = GroupName + ".Enable";

    public static class Pages
    {
        public const string Dashboard = GroupName + ".Dashboard";
        public const string Leads = GroupName + ".Leads";
        public const string FollowUps = GroupName + ".FollowUps";
        public const string Deals = GroupName + ".Deals";
        public const string LeadSources = GroupName + ".LeadSources";
        public const string CustomerTypes = GroupName + ".CustomerTypes";
        public const string SalesPipelines = GroupName + ".SalesPipelines";
        public const string Services = GroupName + ".Services";
        public const string LeadStages = GroupName + ".LeadStages";
        public const string MessengerSettings = GroupName + ".MessengerSettings";
        public const string SheetSettings = GroupName + ".SheetSettings";
    }

    /// <summary>All page features (children of <see cref="Enable"/>).</summary>
    public static readonly string[] AllPages =
    {
        Pages.Dashboard,
        Pages.Leads,
        Pages.FollowUps,
        Pages.Deals,
        Pages.LeadSources,
        Pages.CustomerTypes,
        Pages.SalesPipelines,
        Pages.Services,
        Pages.LeadStages,
        Pages.MessengerSettings,
        Pages.SheetSettings
    };
}
