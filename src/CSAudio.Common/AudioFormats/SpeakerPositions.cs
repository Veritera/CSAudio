// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace CSAudio.Common.AudioFormats;

/// <summary>Speaker position bits for Windows audio channel masks.</summary>
[Flags]
public enum SpeakerPositions : uint
{
    /// <summary>No speaker positions are specified.</summary>
    None = 0,

    /// <summary>Front left speaker.</summary>
    FrontLeft = 0x1,

    /// <summary>Front right speaker.</summary>
    FrontRight = 0x2,

    /// <summary>Front center speaker.</summary>
    FrontCenter = 0x4,

    /// <summary>Low-frequency effects channel.</summary>
    LowFrequency = 0x8,

    /// <summary>Back left speaker.</summary>
    BackLeft = 0x10,

    /// <summary>Back right speaker.</summary>
    BackRight = 0x20,

    /// <summary>Front speaker to the left of center.</summary>
    FrontLeftOfCenter = 0x40,

    /// <summary>Front speaker to the right of center.</summary>
    FrontRightOfCenter = 0x80,

    /// <summary>Back center speaker.</summary>
    BackCenter = 0x100,

    /// <summary>Side left speaker.</summary>
    SideLeft = 0x200,

    /// <summary>Side right speaker.</summary>
    SideRight = 0x400,

    /// <summary>Top center speaker.</summary>
    TopCenter = 0x800,

    /// <summary>Top front left speaker.</summary>
    TopFrontLeft = 0x1000,

    /// <summary>Top front center speaker.</summary>
    TopFrontCenter = 0x2000,

    /// <summary>Top front right speaker.</summary>
    TopFrontRight = 0x4000,

    /// <summary>Top back left speaker.</summary>
    TopBackLeft = 0x8000,

    /// <summary>Top back center speaker.</summary>
    TopBackCenter = 0x10000,

    /// <summary>Top back right speaker.</summary>
    TopBackRight = 0x20000,

    /// <summary>Bits reserved by Windows for future speaker positions.</summary>
    Reserved = 0x7FFC0000,

    /// <summary>Windows SPEAKER_ALL sentinel (0x80000000), representing any speaker configuration.</summary>
    All = 0x80000000
}