using Infinity.Toolkit.FeatureModules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infinity.Toolkit.Tests.FeatureModules;

public class FeatureModuleDiscoveryTests
{
    [Test]
    public void FeatureModuleAttribute_Should_Be_Defined()
    {
        var attribute = typeof(FeatureModuleAttribute);
        attribute.ShouldNotBeNull();
        attribute.IsClass.ShouldBeTrue();
        attribute.BaseType.ShouldBe(typeof(Attribute));
    }

    [Test]
    public void WebFeatureModuleAttribute_Should_Be_Defined()
    {
        var attribute = typeof(WebFeatureModuleAttribute);
        attribute.ShouldNotBeNull();
        attribute.IsClass.ShouldBeTrue();
        attribute.BaseType.ShouldBe(typeof(FeatureModuleAttribute));
    }

    [Test]
    public void FeatureModuleAttribute_Should_Have_Correct_Usage()
    {
        var attributeUsage = typeof(FeatureModuleAttribute)
            .GetCustomAttributes(typeof(AttributeUsageAttribute), false)
            .Cast<AttributeUsageAttribute>()
            .FirstOrDefault();

        attributeUsage.ShouldNotBeNull();
        attributeUsage.ValidOn.ShouldBe(AttributeTargets.Class);
        attributeUsage.AllowMultiple.ShouldBeFalse();
        attributeUsage.Inherited.ShouldBeFalse();
    }

    [Test]
    public void WebFeatureModuleAttribute_Should_Have_Correct_Usage()
    {
        var attributeUsage = typeof(WebFeatureModuleAttribute)
            .GetCustomAttributes(typeof(AttributeUsageAttribute), false)
            .Cast<AttributeUsageAttribute>()
            .FirstOrDefault();

        attributeUsage.ShouldNotBeNull();
        attributeUsage.ValidOn.ShouldBe(AttributeTargets.Class);
        attributeUsage.AllowMultiple.ShouldBeFalse();
        attributeUsage.Inherited.ShouldBeFalse();
    }

    [Test]
    public void FeatureModuleAttribute_Should_Expose_Name_And_Version()
    {
        var attribute = new FeatureModuleAttribute("ModuleA", "2.0.0");

        attribute.Name.ShouldBe("ModuleA");
        attribute.Version.ShouldBe("2.0.0");
    }

    [Test]
    public void FeatureModuleAttribute_Without_Name_Should_Expose_Version()
    {
        var attribute = new FeatureModuleAttribute("2.0.0");

        attribute.Name.ShouldBeNull();
        attribute.Version.ShouldBe("2.0.0");
    }

    [Test]
    public void FeatureModuleAttribute_Without_Version_Should_Expose_Name()
    {
        var attribute = new FeatureModuleAttribute(name: "ModuleA");

        attribute.Name.ShouldBe("ModuleA");
        attribute.Version.ShouldBeNull();
    }

    [Test]
    public void WebFeatureModuleAttribute_Should_Expose_Name_And_Version()
    {
        var attribute = new WebFeatureModuleAttribute("ModuleB", "3.0.0");

        attribute.Name.ShouldBe("ModuleB");
        attribute.Version.ShouldBe("3.0.0");
    }

    [Test]
    public void WebFeatureModuleAttribute_Without_Name_Should_Expose_Version()
    {
        var attribute = new WebFeatureModuleAttribute("3.0.0");

        attribute.Name.ShouldBeNull();
        attribute.Version.ShouldBe("3.0.0");
    }

    [Test]
    public void WebFeatureModuleAttribute_Without_Version_Should_Expose_Name()
    {
        var attribute = new WebFeatureModuleAttribute(name: "ModuleB");

        attribute.Name.ShouldBe("ModuleB");
        attribute.Version.ShouldBeNull();
    }

    [Test]
    public void AddFeatureModules_Should_Discover_Decorated_And_Reflection_Modules()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.AddFeatureModules();

        var provider = builder.Services.BuildServiceProvider();
        var modules = provider.GetServices<IFeatureModuleBase>()
            .Select(x => x.GetType())
            .ToArray();

        modules.ShouldContain(typeof(TestFeatureModule));
        modules.ShouldContain(typeof(TestWebFeatureModule));
        modules.ShouldContain(typeof(TestDirectFeatureModule));
        modules.ShouldContain(typeof(ReflectionOnlyFeatureModule));
    }

    [Test]
    public void AddFeatureModules_Should_Exclude_Module_By_Type()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.AddFeatureModules(options => options.ExcludedModules.Add(typeof(TestFeatureModule)));

        var provider = builder.Services.BuildServiceProvider();
        var modules = provider.GetServices<IFeatureModuleBase>()
            .Select(x => x.GetType())
            .ToArray();

        modules.ShouldNotContain(typeof(TestFeatureModule));
        modules.ShouldContain(typeof(TestWebFeatureModule));
    }

    [Test]
    public void AddFeatureModules_Should_Exclude_Module_By_AppSettings_Module_Name()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["FeatureModules:ExcludedModules:0"] = nameof(TestFeatureModule)
        });

        builder.AddFeatureModules();

        var provider = builder.Services.BuildServiceProvider();
        var modules = provider.GetServices<IFeatureModuleBase>()
            .Select(x => x.GetType())
            .ToArray();

        modules.ShouldNotContain(typeof(TestFeatureModule));
        modules.ShouldContain(typeof(TestWebFeatureModule));
    }

    [Test]
    public void Generated_Metadata_Registry_Should_Contain_Attribute_Name_And_Version()
    {
        var registryType = typeof(TestFeatureModule).Assembly
            .GetType("Infinity.Toolkit.FeatureModules.GeneratedFeatureModuleMetadataRegistry");

        registryType.ShouldNotBeNull();

        var method = registryType.GetMethod(
            "TryGetModuleInfo",
            System.Reflection.BindingFlags.Static |
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Public);

        method.ShouldNotBeNull();

        AssertMetadata(method, typeof(TestFeatureModule), "TestModule", "1.1.0");
        AssertMetadata(method, typeof(TestUnnamedFeatureModule),
            nameof(TestUnnamedFeatureModule), "2.0.0");
        AssertMetadata(method, typeof(TestNamedVersionFeatureModule),
            nameof(TestNamedVersionFeatureModule), "2.1.0");
        AssertMetadata(method, typeof(TestWebFeatureModule), "TestWebModule", "1.2.0");
        AssertMetadata(method, typeof(TestUnnamedWebFeatureModule),
            nameof(TestUnnamedWebFeatureModule), "2.0.0");
        AssertMetadata(method, typeof(TestNamedVersionWebFeatureModule),
            nameof(TestNamedVersionWebFeatureModule), "2.1.0");
        var assemblyVersion = typeof(TestDefaultWebFeatureModule).Assembly.GetName().Version;
        var expectedVersion = assemblyVersion == new Version(0, 0, 0, 0)
            ? "1.0.0"
            : assemblyVersion?.ToString() ?? "1.0.0";
        AssertMetadata(method, typeof(TestDefaultFeatureModule),
            nameof(TestDefaultFeatureModule), expectedVersion);
        AssertMetadata(method, typeof(TestNamedFeatureModule), "CustomFeatureName", expectedVersion);
        AssertMetadata(method, typeof(TestDefaultWebFeatureModule),
            nameof(TestDefaultWebFeatureModule), expectedVersion);
        AssertMetadata(method, typeof(TestNamedWebFeatureModule), "CustomName", expectedVersion);
        AssertMetadata(method, typeof(TestDirectFeatureModule), "DirectModule", "1.3.0");
    }

    private static void AssertMetadata(
        System.Reflection.MethodInfo method,
        Type moduleType,
        string expectedName,
        string expectedVersion)
    {
        var args = new object?[] { moduleType, null };
        var result = method.Invoke(null, args);

        result.ShouldBeOfType<bool>().ShouldBeTrue();
        args[1].ShouldNotBeNull();

        var moduleInfo = args[1].ShouldBeAssignableTo<IModuleInfo>()!;
        moduleInfo.Name.ShouldBe(expectedName);
        moduleInfo.Version.ShouldBe(expectedVersion);
    }
}

[FeatureModule("TestModule", "1.1.0")]
public class TestFeatureModule : FeatureModule;

[FeatureModule("2.0.0")]
public class TestUnnamedFeatureModule : FeatureModule;

[FeatureModule(version: "2.1.0")]
public class TestNamedVersionFeatureModule : FeatureModule;

[FeatureModule]
public class TestDefaultFeatureModule : FeatureModule;

[FeatureModule(name: "CustomFeatureName")]
public class TestNamedFeatureModule : FeatureModule;

[WebFeatureModule("TestWebModule", "1.2.0")]
public class TestWebFeatureModule : WebFeatureModule;

[WebFeatureModule("2.0.0")]
public class TestUnnamedWebFeatureModule : WebFeatureModule;

[WebFeatureModule(version: "2.1.0")]
public class TestNamedVersionWebFeatureModule : WebFeatureModule;

[WebFeatureModule]
public class TestDefaultWebFeatureModule : WebFeatureModule;

[WebFeatureModule(name: "CustomName")]
public class TestNamedWebFeatureModule : WebFeatureModule;

[FeatureModule("DirectModule", "1.3.0")]
public class TestDirectFeatureModule : IFeatureModule
{
    public IModuleInfo ModuleInfo { get; } = new FeatureModuleInfo("DirectModule", "1.3.0");

    public void RegisterModule(IHostApplicationBuilder builder)
    {
    }
}

public class ReflectionOnlyFeatureModule : FeatureModule
{
    public override IModuleInfo ModuleInfo =>
        new FeatureModuleInfo("ReflectionOnlyFeatureModule", "1.0.0");
}
