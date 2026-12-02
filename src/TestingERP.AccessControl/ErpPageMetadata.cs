namespace TestingERP.AccessControl;

public static class ErpPageMetadata
{
    /// <summary>
    /// Marks a permission as a page permission. Page permissions are converted to
    /// per-tenant features automatically by <see cref="ErpPageFeatureDefinitionProvider"/>.
    /// </summary>
    public const string IsPage = "Erp.IsPage";

    /// <summary>
    /// Marks a feature as the module-level feature that owns a group of pages.
    /// </summary>
    public const string IsModule = "Erp.IsModule";

    /// <summary>
    /// Stores the module feature name on a page permission or page feature.
    /// </summary>
    public const string ModuleFeature = "Erp.ModuleFeature";
}
