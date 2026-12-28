// ReSharper disable InconsistentNaming

using CSAudio.Common.Identifiers;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO;

/// <summary>
///     Declares the CLSID, processing limits and version information for an effect. The source generator emits the runtime metadata for the factory.
/// </summary>
[PublicAPI]
[BaseTypeRequired(typeof(APOBase))]
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class APOMetadataAttribute : Attribute
{
    /// <summary>IID of <c>IAudioProcessingObject</c>.</summary>
    public static readonly Guid IID_IAudioProcessingObject = InterfaceIDs.IAudioProcessingObject;

    /// <summary>IID of <c>IAudioProcessingObjectRT</c>.</summary>
    public static readonly Guid IID_IAudioProcessingObjectRT = InterfaceIDs.IAudioProcessingObjectRT;

    /// <summary>IID of <c>IAudioProcessingObjectConfiguration</c>.</summary>
    public static readonly Guid IID_IAudioProcessingObjectConfiguration =
        InterfaceIDs.IAudioProcessingObjectConfiguration;

    /// <summary>IID of <c>IAudioSystemEffects</c>.</summary>
    public static readonly Guid IID_IAudioSystemEffects = InterfaceIDs.IAudioSystemEffects;

    /// <summary>IID of <c>IAudioSystemEffects2</c>.</summary>
    public static readonly Guid IID_IAudioSystemEffects2 = InterfaceIDs.IAudioSystemEffects2;

    /// <summary>IID of <c>IAudioSystemEffects3</c>.</summary>
    public static readonly Guid IID_IAudioSystemEffects3 = InterfaceIDs.IAudioSystemEffects3;

    /// <summary>IID of <c>IAudioDeviceModulesClient</c>.</summary>
    public static readonly Guid IID_IAudioDeviceModulesClient = InterfaceIDs.IAudioDeviceModulesClient;

    /// <summary>IID of <c>IAudioProcessingObjectNotifications</c>.</summary>
    public static readonly Guid IID_IAudioProcessingObjectNotifications =
        InterfaceIDs.IAudioProcessingObjectNotifications;

    /// <summary>Creates APO metadata without assigning an effect slot.</summary>
    public APOMetadataAttribute(
        [LocalizationRequired(false)] string classId,
        string friendlyName,
        string copyrightInfo,
        uint majorVersion,
        uint minorVersion,
        APOProcessingOptions flags,
        uint minInputConnections,
        uint maxInputConnections,
        uint minOutputConnections,
        uint maxOutputConnections,
        uint maxInstances)
        : this(classId, friendlyName, copyrightInfo, majorVersion, minorVersion, flags, EffectType.None,
            minInputConnections, maxInputConnections, minOutputConnections, maxOutputConnections, maxInstances)
    {
    }

    /// <summary>Creates APO metadata with an explicit effect slot type.</summary>
    public APOMetadataAttribute(
        [LocalizationRequired(false)] string classId,
        string friendlyName,
        string copyrightInfo,
        uint majorVersion,
        uint minorVersion,
        APOProcessingOptions flags,
        EffectType effectType,
        uint minInputConnections,
        uint maxInputConnections,
        uint minOutputConnections,
        uint maxOutputConnections,
        uint maxInstances)
    {
        ClassId = Guid.TryParse(input: classId, result: out Guid parsed)
            ? parsed
            : throw new ArgumentException(message: $"'{classId}' is not a valid CLSID.", paramName: nameof(classId));

        FriendlyName = friendlyName;
        CopyrightInfo = copyrightInfo;
        MajorVersion = majorVersion;
        MinorVersion = minorVersion;
        Flags = flags;
        EffectType = effectType;
        MinInputConnections = minInputConnections;
        MaxInputConnections = maxInputConnections;
        MinOutputConnections = minOutputConnections;
        MaxOutputConnections = maxOutputConnections;
        MaxInstances = maxInstances;
    }

    /// <summary>COM class identifier used for activation and registration of this effect.</summary>
    public Guid ClassId { get; }

    /// <summary>Human-readable name copied into the registration descriptor and registry.</summary>
    public string FriendlyName { get; }

    /// <summary>Copyright text included in the effect's registration metadata.</summary>
    public string CopyrightInfo { get; }

    /// <summary>Major component of the version published to the audio engine.</summary>
    public uint MajorVersion { get; }

    /// <summary>Minor component of the version published to the audio engine.</summary>
    public uint MinorVersion { get; }

    /// <summary>Processing flags used for registration and connection-format validation.</summary>
    public APOProcessingOptions Flags { get; }

    /// <summary>Type of the effect used for registration and connection-format validation (StreamEffect, ModeEffect, or EndpointEffect).</summary>
    public EffectType EffectType { get; }

    /// <summary>Minimum number of input connections accepted during lock validation.</summary>
    public uint MinInputConnections { get; }

    /// <summary>Maximum number of input connections accepted during lock validation.</summary>
    public uint MaxInputConnections { get; }

    /// <summary>Minimum number of output connections accepted during lock validation.</summary>
    public uint MinOutputConnections { get; }

    /// <summary>Maximum number of output connections accepted during lock validation.</summary>
    public uint MaxOutputConnections { get; }

    internal uint EffectiveMaxInputConnections => Math.Min(MaxInputConnections, APOBase.MaxStackConnections);

    internal uint EffectiveMaxOutputConnections => Math.Min(MaxOutputConnections, APOBase.MaxStackConnections);

    /// <summary>Maximum simultaneous instance count advertised to the audio engine.</summary>
    public uint MaxInstances { get; }
}