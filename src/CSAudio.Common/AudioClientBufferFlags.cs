namespace CSAudio.Common;

/// <summary>Status flags associated with a WASAPI audio packet.</summary>
[Flags]
public enum AudioClientBufferFlags : uint
{
    /// <summary>No packet status flags are set.</summary>
    None = 0,

    /// <summary>The packet's device position is discontinuous with the previous packet.</summary>
    DataDiscontinuity = 0x1,

    /// <summary>Interpret all frames in the packet as digital silence.</summary>
    Silent = 0x2,

    /// <summary>The packet's timestamp is uncertain.</summary>
    TimestampError = 0x4
}