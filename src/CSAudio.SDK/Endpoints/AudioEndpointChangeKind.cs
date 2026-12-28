using JetBrains.Annotations;

namespace CSAudio.SDK.Endpoints;

/// <summary>Kind of change reported by the Windows audio endpoint service.</summary>
[PublicAPI]
public enum AudioEndpointChangeKind
{
    /// <summary>An endpoint was added.</summary>
    Added,

    /// <summary>An endpoint was removed.</summary>
    Removed,

    /// <summary>The device state of an endpoint changed.</summary>
    StateChanged,

    /// <summary>The default endpoint for a data flow and role changed.</summary>
    DefaultChanged,

    /// <summary>An endpoint property changed.</summary>
    PropertyChanged
}