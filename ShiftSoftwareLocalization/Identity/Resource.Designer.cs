// The compiler treats every *.Designer.cs file as generated code, which needs nullable annotations switched on here.
#nullable enable

namespace ShiftSoftwareLocalization.Identity;

/// <summary>
/// Names the Identity resources (<c>Resource.resx</c> and its cultures). Strings are looked up by their English text
/// through <see cref="ResourceManager"/> or a localizer built on this type.
/// </summary>
/// <remarks>
/// Written by hand, not generated (the project file gives Identity\Resource.resx no generator). Visual Studio's
/// generator turned keys such as "Resetting password…" into property names with characters C# refuses, so the
/// project stopped compiling; and nothing used the generated properties.
/// </remarks>
public class Resource
{
    private static System.Resources.ResourceManager? resourceManager;

    internal Resource()
    {
    }

    /// <summary>The resource manager for the Identity strings.</summary>
    public static System.Resources.ResourceManager ResourceManager =>
        resourceManager ??= new System.Resources.ResourceManager("ShiftSoftwareLocalization.Identity.Resource", typeof(Resource).Assembly);

    /// <summary>The culture lookups through this class use; null uses the current UI culture.</summary>
    public static System.Globalization.CultureInfo? Culture { get; set; }
}
