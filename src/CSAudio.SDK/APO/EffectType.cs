using JetBrains.Annotations;

namespace CSAudio.SDK.APO;

/// <summary>Windows endpoint effect slots that can host an APO.</summary>
[PublicAPI]
[Flags]
public enum EffectType
{
    /// <summary>No effect slot is selected.</summary>
    None = 0,

    /// <summary>Stream effect (SFX) slot.</summary>
    StreamEffect = 1 << 0,

    /// <summary>Mode effect (MFX) slot.</summary>
    ModeEffect = 1 << 1,

    /// <summary>Endpoint effect (EFX) slot.</summary>
    EndpointEffect = 1 << 2,

    /// <summary>All three supported effect slots.</summary>
    All = StreamEffect | ModeEffect | EndpointEffect
}