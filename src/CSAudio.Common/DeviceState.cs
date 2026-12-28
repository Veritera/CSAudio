namespace CSAudio.Common;

/// <summary>State flags for a Windows audio endpoint.</summary>
[Flags]
public enum DeviceState : uint
{
    /// <summary>The endpoint is available for use.</summary>
    Active = 0x1,

    /// <summary>The endpoint is disabled.</summary>
    Disabled = 0x2,

    /// <summary>The endpoint's device is absent.</summary>
    NotPresent = 0x4,

    /// <summary>The endpoint is disconnected from its jack.</summary>
    Unplugged = 0x8,

    /// <summary>Mask that selects endpoints in any of the four states.</summary>
    All = Active | Disabled | NotPresent | Unplugged
}