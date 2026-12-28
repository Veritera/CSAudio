namespace CSAudio.Common;

/// <summary>Role for which Windows selects a default audio endpoint.</summary>
public enum Role
{
    /// <summary>Interactive system and application audio.</summary>
    Console = 0,

    /// <summary>Media playback or recording.</summary>
    Multimedia = 1,

    /// <summary>Voice communications.</summary>
    Communications = 2,

    /// <summary>Native enumeration count sentinel. Pass one of the three endpoint roles when selecting a device.</summary>
    EnumCount = Communications + 1
}