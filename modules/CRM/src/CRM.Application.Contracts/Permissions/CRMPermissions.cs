namespace CRM.Permissions;

/// <summary>
/// Tenant-managed CRUD permissions for CRM pages.
/// Each permission requires the matching host feature (see <see cref="CRMPermissionDefinitionProvider"/>),
/// so host-level restrictions always override tenant grants.
/// </summary>
public static class CRMPermissions
{
    public const string GroupName = "CRM";

    public static class Dashboard
    {
        public const string Default = GroupName + ".Dashboard";
    }

    public static class Leads
    {
        public const string Default = GroupName + ".Leads";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class FollowUps
    {
        public const string Default = GroupName + ".FollowUps";
        public const string Edit = Default + ".Edit";
    }

    public static class Deals
    {
        public const string Default = GroupName + ".Deals";
        public const string Edit = Default + ".Edit";
    }

    public static class LeadSources
    {
        public const string Default = GroupName + ".LeadSources";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class CustomerTypes
    {
        public const string Default = GroupName + ".CustomerTypes";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class SalesPipelines
    {
        public const string Default = GroupName + ".SalesPipelines";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Services
    {
        public const string Default = GroupName + ".Services";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class LeadStages
    {
        public const string Default = GroupName + ".LeadStages";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class MessengerSettings
    {
        public const string Default = GroupName + ".MessengerSettings";
        public const string Edit = Default + ".Edit";
    }

    public static class SheetSettings
    {
        public const string Default = GroupName + ".SheetSettings";
        public const string Edit = Default + ".Edit";
    }
}
