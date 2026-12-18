// The compiler treats every *.Designer.cs file as generated code, which needs nullable annotations switched on here.
#nullable enable

namespace ShiftSoftwareLocalization.Auth;

/// <summary>
/// Names the texts of the ready-made sign-in endpoints (<c>Resource.resx</c> and its cultures). A text is looked up by its
/// English text, and a field by its name, through <see cref="ResourceManager"/>.
/// </summary>
/// <remarks>Written by hand, like the Identity resource class: the keys are sentences, not property names.</remarks>
public class Resource
{
    private static System.Resources.ResourceManager? resourceManager;

    internal Resource()
    {
    }

    /// <summary>The resource manager for the endpoints' texts.</summary>
    public static System.Resources.ResourceManager ResourceManager =>
        resourceManager ??= new System.Resources.ResourceManager("ShiftSoftwareLocalization.Auth.Resource", typeof(Resource).Assembly);
}
