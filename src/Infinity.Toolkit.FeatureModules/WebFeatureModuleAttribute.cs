namespace Infinity.Toolkit.FeatureModules;

/// <summary>
/// Marks a class as a web feature module for compile-time discovery by the source generator.
/// The attributed class must implement <see cref="IWebFeatureModule"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class WebFeatureModuleAttribute(string? name, string? version = null)
    : FeatureModuleAttribute(name, version)
{
    /// <summary>
    /// Uses the decorated class name and assembly version as the generated module metadata.
    /// </summary>
    public WebFeatureModuleAttribute() : this(null, null)
    {
    }

    /// <summary>
    /// Uses the decorated class name as the generated module name.
    /// </summary>
    public WebFeatureModuleAttribute(string version) : this(null, version)
    {
    }
}
