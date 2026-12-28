using static CSAudio.Common.AudioFormats.SpeakerPositions;

namespace CSAudio.Common.AudioFormats;

/// <summary>Standard Windows speaker channel masks (KSAUDIO_SPEAKER_*) defined in ksmedia.h.</summary>
public static class SpeakerConfigurations
{
    /// <summary>One front center channel.</summary>
    public const SpeakerPositions Mono = FrontCenter;

    /// <summary>Front left and right channels.</summary>
    public const SpeakerPositions Stereo = FrontLeft | FrontRight;

    /// <summary>Front left and right, and back left and right channels.</summary>
    public const SpeakerPositions Quad = Stereo | BackLeft | BackRight;

    /// <summary>Front left, right and center, and a back center channel.</summary>
    public const SpeakerPositions Surround = Stereo | FrontCenter | BackCenter;

    /// <summary>Front left, right and center, LFE, and back left and right channels.</summary>
    /// <remarks>Matches KSAUDIO_SPEAKER_5POINT1_BACK. <see cref="FivePointOneSurround"/> uses side positions.</remarks>
    public const SpeakerPositions FivePointOneBack = Quad | FrontCenter | LowFrequency;

    /// <summary>Front left, right and center, LFE, and side left and right channels.</summary>
    public const SpeakerPositions FivePointOneSurround = Stereo | FrontCenter | LowFrequency | SideLeft | SideRight;

    /// <summary>Back 5.1 with two extra front channels to the left and right of center.</summary>
    /// <remarks>Matches the legacy KSAUDIO_SPEAKER_7POINT1 mask. <see cref="SevenPointOneSurround"/> uses side channels.</remarks>
    public const SpeakerPositions SevenPointOne = FivePointOneBack | FrontLeftOfCenter | FrontRightOfCenter;

    /// <summary>Back 5.1 with additional side left and right channels.</summary>
    public const SpeakerPositions SevenPointOneSurround = FivePointOneBack | SideLeft | SideRight;
}