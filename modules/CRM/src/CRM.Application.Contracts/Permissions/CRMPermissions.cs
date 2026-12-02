using TestingERP.AccessControl;

namespace CRM.Permissions;

public static class CRMPermissions
{
    public const string GroupName = "CRM";

    public static class LeadSources
    {
        public const string Page = GroupName + ".LeadSources";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class CustomerTypes
    {
        public const string Page = GroupName + ".CustomerTypes";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class SalesPipelines
    {
        public const string Page = GroupName + ".SalesPipelines";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class Services
    {
        public const string Page = GroupName + ".Services";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class LeadStages
    {
        public const string Page = GroupName + ".LeadStages";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class Leads
    {
        public const string Page = GroupName + ".Leads";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class FollowUps
    {
        public const string Page = GroupName + ".FollowUps";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class Deals
    {
        public const string Page = GroupName + ".Deals";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class Messenger
    {
        public const string Page = GroupName + ".Messenger";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class Sheets
    {
        public const string Page = GroupName + ".Sheets";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static class Dashboard
    {
        public const string Page = GroupName + ".Dashboard";
        public const string View = Page + ".View";
        public const string Create = Page + ".Create";
        public const string Edit = Page + ".Edit";
        public const string Delete = Page + ".Delete";
    }

    public static string[] GetPagePermissions()
    {
        return new[]
        {
            LeadSources.Page,
            CustomerTypes.Page,
            SalesPipelines.Page,
            Services.Page,
            LeadStages.Page,
            Leads.Page,
            FollowUps.Page,
            Deals.Page,
            Messenger.Page,
            Sheets.Page,
            Dashboard.Page
        };
    }
}
