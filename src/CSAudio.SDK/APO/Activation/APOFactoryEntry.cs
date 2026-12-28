using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Activation;

/// <summary>
///     One entry of the APO factory table: the CLSID Windows asks for, the registration metadata
///     and the constructor the class factory uses to create an instance.
/// </summary>
/// <param name="ClassId">The APO CLSID.</param>
/// <param name="Metadata">The registration metadata of the APO.</param>
/// <param name="Create">Creates a new APO instance. Must not return <see langword="null" />.</param>
[PublicAPI]
public readonly record struct APOFactoryEntry(
    Guid ClassId,
    APOMetadataAttribute Metadata,
    Func<APOBase> Create)
{
    /// <summary>Optional command-line name used by <c>DllInstall</c> in addition to the friendly name and CLSID.</summary>
    public string? Name { get; init; }
}