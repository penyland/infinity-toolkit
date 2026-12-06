namespace Infinity.Toolkit.FeatureModules;

/// <summary>
/// Marks a class as a feature module for compile-time discovery by the source generator.
/// The attributed class must implement <see cref="IFeatureModule"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class FeatureModuleAttribute(string? name, string? version = null) : Attribute
{
    /// <summary>
    /// Uses the decorated class name and assembly version as the generated module metadata.
    /// </summary>
    public FeatureModuleAttribute() : this(null, null)
    {
    }

    /// <summary>
    /// Uses the decorated class name as the generated module name.
    /// </summary>
    public FeatureModuleAttribute(string version) : this(null, version)
    {
    }

    /// <summary>
    /// The explicitly supplied name, or null when the decorated class name is used.
    /// </summary>
    public string? Name { get; } = name;

    /// <summary>
    /// The explicitly supplied version, or null when the assembly version is used.
    /// </summary>
    public string? Version { get; } = version;
}
